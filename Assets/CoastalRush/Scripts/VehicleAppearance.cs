using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CoastalRush {
// Per-car finish materials, reactive brake lights, and ground contact shadow.
[RequireComponent(typeof(CarController))]
public sealed class VehicleAppearance : MonoBehaviour {
    readonly Dictionary<Material, Material> copies = new Dictionary<Material, Material>();
    CarController car;
    Material brakeLightMat;
    readonly List<Material> brakeMaterials = new List<Material>();
    readonly List<Material> caliperMaterials = new List<Material>();
    Texture2D shadowTex;
    Material shadowMat;
    Mesh shadowMesh;
    GameObject shadowQuad;

    void Awake() {
        car = GetComponent<CarController>();
        var paint = car.bodyPaint;

        foreach (var renderer in GetComponentsInChildren<Renderer>(true)) {
            var materials = renderer.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < materials.Length; i++) {
                var original = materials[i];
                if (!original) continue;
                bool isPaint = original == paint;
                string kind = original.name;
                if (!isPaint && kind != "Rim1" && kind != "Rim2" && kind != "Disc" && kind != "Brake" && kind != "Headlight" && kind != "Brakelight")
                    continue;

                if (!copies.TryGetValue(original, out var finish)) {
                    finish = new Material(original) { name = original.name + " (vehicle finish)" };
                    copies.Add(original, finish);
                    if (isPaint) {
                        ConfigurePaint(finish);
                        car.bodyPaint = finish;
                    } else if (kind == "Rim1") {
                        SetColor(finish, "baseColorFactor", Palette.RimDark);
                        SetFloat(finish, "metallicFactor", 0.85f);
                        SetFloat(finish, "roughnessFactor", 0.22f);
                        SetColor(finish, "emissiveFactor", Palette.RimDarkEmit);
                    } else if (kind == "Rim2") {
                        SetColor(finish, "baseColorFactor", Palette.RimAlloy);
                        SetFloat(finish, "metallicFactor", 0.9f);
                        SetFloat(finish, "roughnessFactor", 0.18f);
                        SetColor(finish, "emissiveFactor", Palette.RimAlloyEmit);
                    } else if (kind == "Disc") {
                        SetFloat(finish, "roughnessFactor", 0.35f);
                    } else if (kind == "Brake") {
                        caliperMaterials.Add(finish);
                        SetColor(finish, "baseColorFactor", Palette.CaliperRed);
                        SetColor(finish, "emissiveFactor", Palette.CaliperEmit);
                    } else if (kind == "Headlight") {
                        SetColor(finish, "emissiveFactor", Palette.HeadlightEmit);
                    } else if (kind == "Brakelight") {
                        brakeLightMat = finish;
                        SetColor(finish, "emissiveFactor", Palette.BrakeIdleEmit);
                    }
                }
                materials[i] = finish;
                changed = true;
            }
            if (changed) renderer.sharedMaterials = materials;
        }
        CreateContactShadow();
    }

    void CreateContactShadow() {
        const int size = 64;
        shadowTex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++) {
            for (int x = 0; x < size; x++) {
                float u = (x / (size - 1f)) * 2f - 1f;
                float v = (y / (size - 1f)) * 2f - 1f;
                float r2 = u * u + v * v;
                float a = Mathf.Pow(Mathf.Clamp01(1f - r2), 1.8f) * 0.62f;
                shadowTex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
            }
        }
        shadowTex.Apply();

        var shader = Shader.Find("HDRP/Unlit");
        if (!shader) return;
        shadowMat = new Material(shader) { name = "Car Contact Shadow" };
        shadowMat.SetColor("_UnlitColor", Palette.ShadowTint);
        shadowMat.SetTexture("_UnlitColorMap", shadowTex);
        shadowMat.SetFloat("_SurfaceType", 1f);
        shadowMat.SetFloat("_BlendMode", 0f);
        shadowMat.SetFloat("_AlphaCutoffEnable", 0f);
        shadowMat.SetFloat("_ZWrite", 0f);
        shadowMat.renderQueue = 2950;
        HDMaterial.ValidateMaterial(shadowMat);

        shadowMesh = new Mesh {
            name = "Contact shadow quad",
            vertices = new[] {
                new Vector3(-0.5f, 0f, -0.5f),
                new Vector3(0.5f, 0f, -0.5f),
                new Vector3(-0.5f, 0f, 0.5f),
                new Vector3(0.5f, 0f, 0.5f)
            },
            normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
            uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) },
            triangles = new[] { 0, 2, 1, 1, 2, 3 }
        };
        shadowMesh.RecalculateBounds();

        shadowQuad = new GameObject("Contact shadow", typeof(MeshFilter), typeof(MeshRenderer));
        shadowQuad.transform.SetParent(transform, false);
        shadowQuad.transform.localPosition = new Vector3(0f, 0.08f, 0.14f);
        shadowQuad.transform.localScale = new Vector3(2.35f, 1f, 4.75f);
        shadowQuad.GetComponent<MeshFilter>().sharedMesh = shadowMesh;
        var r = shadowQuad.GetComponent<MeshRenderer>();
        r.sharedMaterial = shadowMat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    public void BindCustomAppearance(Material customBrakeMat, Color caliperColor) {
        if (customBrakeMat) brakeLightMat = customBrakeMat;
        for (int i = 0; i < caliperMaterials.Count; i++) {
            var m = caliperMaterials[i];
            if (!m) continue;
            SetColor(m, "baseColorFactor", caliperColor);
            SetColor(m, "_BaseColor", caliperColor);
        }
    }

    static void SetFloat(Material m, string property, float value) { if (m.HasProperty(property)) m.SetFloat(property, value); }
    static void SetColor(Material m, string property, Color value) { if (m.HasProperty(property)) m.SetColor(property, value); }

    public static void ConfigurePaint(Material paint) {
        if (!paint) return;
        // A painted clear coat has a colored base and a glossy, mostly dielectric top layer.
        SetFloat(paint, "_Metallic", 0.12f);
        SetFloat(paint, "_Smoothness", 0.86f);
        SetFloat(paint, "_CoatMask", 0.65f);
    }

    void LateUpdate() {
        if (brakeLightMat && car) {
            bool braking = car.BrakeAmount > 0.1f || car.Handbrake || car.CurrentGear == 0;
            float glow = braking ? 5.2f : 1.15f;
            var glowColor = new Color(glow, 0.03f, 0.015f, 1f);
            SetColor(brakeLightMat, "emissiveFactor", glowColor);
            SetColor(brakeLightMat, "_EmissiveColor", glowColor);
        }

        if (shadowQuad && car && car.wheels != null && car.wheels.Length > 0) {
            bool grounded = car.wheels[0].GetGroundHit(out var hit);
            if (grounded) {
                Vector3 localPos = transform.InverseTransformPoint(hit.point);
                shadowQuad.transform.localPosition = new Vector3(0f, Mathf.Clamp(localPos.y + 0.035f, -0.15f, 0.2f), 0.14f);
            }
        }
    }

    void OnDestroy() {
        if (shadowQuad) Destroy(shadowQuad);
        if (shadowMesh) Destroy(shadowMesh);
        if (shadowMat) Destroy(shadowMat);
        if (shadowTex) Destroy(shadowTex);
        foreach (var material in copies.Values) if (material) Destroy(material);
    }
}
}
