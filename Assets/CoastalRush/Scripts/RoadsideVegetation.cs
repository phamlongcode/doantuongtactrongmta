using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CoastalRush {
    // Roadside grass and pine groves share instanced meshes for lush coastal density at high FPS.
    public sealed class RoadsideVegetation : MonoBehaviour {
        struct Section {
            public Bounds bounds;
            public Matrix4x4[] patches;
        }

        readonly List<Section> sections = new List<Section>();
        Mesh mesh;
        Material foliage;
        Camera roadCamera;

        GameObject grovesRoot;
        public bool enableGreenFoliage = true;

        void Start() {
            RebuildForRoute();
        }

        public void RebuildForRoute() {
            sections.Clear();
            if (grovesRoot) Destroy(grovesRoot);
            if (!enableGreenFoliage) return;

            var course = GetComponent<RaceDirector>();
            var patch = Resources.Load<GameObject>("CoastalGrassPatch");
            var ground = GameObject.Find("Coastal land");
            roadCamera = Camera.main;
            if (!course || course.route == null || !patch || !ground || !roadCamera ||
                !ground.TryGetComponent<Collider>(out var terrain)) return;

            var model = patch.GetComponentInChildren<MeshFilter>();
            if (!model || !model.TryGetComponent<Renderer>(out var renderer)) return;
            mesh = model.sharedMesh;
            if (!foliage) {
                foliage = new Material(renderer.sharedMaterial) { enableInstancing = true };
                if (foliage.HasProperty("baseColorFactor"))
                    foliage.SetColor("baseColorFactor", Palette.GrassFactorTint);
                if (foliage.HasProperty("_BaseColor"))
                    foliage.SetColor("_BaseColor", Palette.GrassBaseTint);
            }

            var random = new System.Random(18052);
            var route = course.route;
            PlantGroves(route, terrain);

            const int nodesPerSection = 4;
            for (int start = 0; start < route.Length; start += nodesPerSection) {
                var matrices = new List<Matrix4x4>();
                var bounds = new Bounds(route[start], Vector3.zero);
                for (int node = start; node < Mathf.Min(route.Length, start + nodesPerSection); node++) {
                    Vector3 a = route[node], b = route[(node + 1) % route.Length];
                    Vector3 across = Vector3.Cross(Vector3.up, b - a).normalized;
                    for (int i = 0; i < 24; i++) {
                        float along = (float)random.NextDouble();
                        float edge = (float)random.NextDouble();
                        float distance = 10.4f + edge * edge * 14.5f;
                        var origin = Vector3.Lerp(a, b, along) + across * (i % 2 == 0 ? distance : -distance) + Vector3.up * 35f;
                        if (!terrain.Raycast(new Ray(origin, Vector3.down), out var hit, 75f) || hit.normal.y < 0.65f || hit.point.y < 0.4f)
                            continue;
                        float size = Mathf.Lerp(1.1f, 2.15f, (float)random.NextDouble());
                        var orientation = Quaternion.FromToRotation(Vector3.up, hit.normal)
                            * Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
                        var position = hit.point - Vector3.up * 0.03f;
                        matrices.Add(Matrix4x4.TRS(position, orientation, Vector3.one * size));
                        bounds.Encapsulate(position);
                    }
                }
                if (matrices.Count == 0) continue;
                bounds.Expand(8f);
                sections.Add(new Section { bounds = bounds, patches = matrices.ToArray() });
            }
        }

        void PlantGroves(Vector3[] route, Collider terrain) {
            var forest = GameObject.Find("Coastal pine forest");
            if (!forest || forest.transform.childCount == 0) return;
            var template = forest.transform.GetChild(0);
            grovesRoot = new GameObject("Roadside pine groves");
            grovesRoot.transform.SetParent(transform, false);
            var random = new System.Random(921);
            for (int i = 0; i < route.Length; i += random.Next(3, 7)) {
                int side = random.Next(2) == 0 ? -1 : 1;
                int trees = random.Next(3, 6);
                for (int j = 0; j < trees; j++) {
                    int n = (i + j / 2) % route.Length;
                    var edge = route[(n + 1) % route.Length] - route[n];
                    var across = Vector3.Cross(Vector3.up, edge).normalized;
                    float distance = 14.5f + (float)random.NextDouble() * 16f;
                    var sample = route[n] + edge * (float)random.NextDouble() + across * (side * distance);
                    if (!terrain.Raycast(new Ray(sample + Vector3.up * 40f, Vector3.down), out var hit, 85f) || hit.normal.y < 0.72f || hit.point.y < 0.5f)
                        continue;
                    var tree = Instantiate(template, hit.point - Vector3.up * 0.12f,
                        Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f), grovesRoot.transform);
                    tree.localScale = Vector3.one * Mathf.Lerp(1.35f, 2.45f, (float)random.NextDouble());
                }
            }
        }

        void LateUpdate() {
            if (!enableGreenFoliage || !foliage || !roadCamera) return;
            var view = roadCamera.transform.position;
            var draw = new RenderParams(foliage) { shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true };
            foreach (var section in sections) {
                if (section.bounds.SqrDistance(view) > 155f * 155f) continue;
                draw.worldBounds = section.bounds;
                Graphics.RenderMeshInstanced(draw, mesh, 0, section.patches);
            }
        }

        void OnDestroy() {
            if (foliage) Destroy(foliage);
        }
    }
}
