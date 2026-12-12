using System.Collections.Generic;
using UnityEngine;

namespace CoastalRush {
    // Continuous corrugated steel guardrails on both sides of the coastal road.
    public sealed class GuardrailMesh : MonoBehaviour {
        Mesh surface;
        Mesh collisionSurface;
        Material steel;
        PhysicsMaterial contactMaterial;

        static Vector3 RailCenter(Vector3[] route, int index, int side) {
            var direction = route[(index + 1) % route.Length] - route[(index + route.Length - 1) % route.Length];
            return route[index] + Vector3.Cross(Vector3.up, direction).normalized * (side * 10f);
        }

        public void BuildCollision(Vector3[] route, PhysicsMaterial lowFriction) {
            contactMaterial = lowFriction;
            var vertices = new Vector3[route.Length * 4];
            var indices = new int[route.Length * 12];
            int cursor = 0;
            for (int side = -1; side <= 1; side += 2) {
                int first = side < 0 ? 0 : route.Length * 2;
                for (int i = 0; i < route.Length; i++) {
                    var center = RailCenter(route, i, side);
                    int a = first + i * 2, b = first + ((i + 1) % route.Length) * 2;
                    vertices[a] = center - Vector3.up * 8f;
                    vertices[a+1] = center + Vector3.up * 24f;
                    // Both strips face the driving surface. There is no horizontal lip for a tire to climb.
                    indices[cursor++] = a; indices[cursor++] = side > 0 ? b : a+1; indices[cursor++] = side > 0 ? a+1 : b;
                    indices[cursor++] = b; indices[cursor++] = side > 0 ? b+1 : a+1; indices[cursor++] = side > 0 ? a+1 : b+1;
                }
            }
            collisionSurface = new Mesh { name = "Continuous roadside collision", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            collisionSurface.vertices = vertices; collisionSurface.triangles = indices;
            collisionSurface.RecalculateBounds();
            var wall = new GameObject("Smooth guardrail collision");
            wall.transform.SetParent(transform, false);
            var collider = wall.AddComponent<MeshCollider>();
            collider.sharedMesh = collisionSurface; collider.sharedMaterial = lowFriction;
        }

        public void Build(Vector3[] route, Material original, Collider ground) {
            var vertices = new List<Vector3>(route.Length * 160);
            var triangles = new List<int>(route.Length * 240);
            var sides = new Vector3[route.Length];
            for (int i = 0; i < route.Length; i++) {
                var direction = route[(i + 1) % route.Length] - route[(i + route.Length - 1) % route.Length];
                sides[i] = Vector3.Cross(Vector3.up, direction).normalized;
            }

            Vector2[] fold = {
                new(.066f,.18f), new(-.045f,.15f), new(-.075f,.085f),
                new(.035f,0f), new(-.075f,-.085f), new(-.045f,-.15f), new(.066f,-.18f)
            };

            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool flip) {
                int v = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
                if (!flip) {
                    triangles.Add(v); triangles.Add(v + 1); triangles.Add(v + 2);
                    triangles.Add(v); triangles.Add(v + 2); triangles.Add(v + 3);
                } else {
                    triangles.Add(v); triangles.Add(v + 2); triangles.Add(v + 1);
                    triangles.Add(v); triangles.Add(v + 3); triangles.Add(v + 2);
                }
            }

            var centers = new Vector3[route.Length];
            for (int s = -1; s <= 1; s += 2) {
                bool flip = s < 0;
                for (int i = 0; i < route.Length; i++)
                    centers[i] = RailCenter(route, i, s) + Vector3.up * 0.67f;

                for (int i = 0; i < route.Length; i++) {
                    int j = (i + 1) % route.Length;
                    Vector3 Profile(int n, Vector2 f) => centers[n] + sides[n] * (f.x * s) + Vector3.up * f.y;
                    for (int p = 0; p < fold.Length - 1; p++)
                        Quad(Profile(i, fold[p]), Profile(i, fold[p + 1]), Profile(j, fold[p + 1]), Profile(j, fold[p]), flip);
                    Quad(Profile(i, fold[0]), Profile(j, fold[0]), Profile(j, fold[fold.Length - 1]), Profile(i, fold[fold.Length - 1]), flip);

                    var along = Vector3.ProjectOnPlane(centers[j] - centers[i], Vector3.up).normalized;
                    int posts = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(centers[j], centers[i]) / 3.5f));
                    for (int post = 0; post < posts; post++) {
                        float t = (float)post / posts;
                        Vector3 side = Vector3.Lerp(sides[i], sides[j], t).normalized;
                        Vector3 top = Vector3.Lerp(centers[i], centers[j], t) + side * (s * 0.12f) + Vector3.up * 0.12f;
                        Vector3 foot = top - Vector3.up * 1.15f;
                        if (ground && ground.Raycast(new Ray(top + Vector3.up * 7f, Vector3.down), out var hit, 16f))
                            foot.y = Mathf.Min(top.y - 0.4f, hit.point.y - 0.07f);
                        Vector3 across = side * 0.065f, depth = along * 0.062f;
                        Vector3[] corners = { across + depth, across - depth, -across - depth, -across + depth };
                        for (int k = 0; k < 4; k++) {
                            var a = corners[k]; var b = corners[(k + 1) % 4];
                            Quad(top + a, foot + a, foot + b, top + b, false);
                        }
                    }
                }
            }

            surface = new Mesh { name = "Galvanized roadside barrier", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            surface.SetVertices(vertices);
            surface.SetTriangles(triangles, 0);
            surface.RecalculateNormals();
            surface.RecalculateBounds();
            gameObject.AddComponent<MeshFilter>().sharedMesh = surface;

            steel = new Material(original) { name = "Galvanized steel" };
            steel.SetColor("_BaseColor", new Color(0.56f, 0.58f, 0.60f));
            steel.SetFloat("_Metallic", 0.84f);
            steel.SetFloat("_Smoothness", 0.52f);
            gameObject.AddComponent<MeshRenderer>().sharedMaterial = steel;
        }

        void OnDestroy() {
            if (surface) Destroy(surface);
            if (collisionSurface) Destroy(collisionSurface);
            if (contactMaterial) Destroy(contactMaterial);
            if (steel) Destroy(steel);
        }
    }
}
