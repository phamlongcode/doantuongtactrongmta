using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CoastalRush {
/// <summary>
/// 3 visually and geographically distinct coastal circuits with full biome transformation:
/// 0: Green Pine Coastal Canyon (Afternoon), 1: Red Rock Sunset Gorge (Desert), 2: Midnight Neon Touge (Night).
/// All materials & Volume profiles are safely cloned at runtime so disk assets remain untouched.
/// </summary>
public static class TrackCatalog {
    public struct TrackSpec {
        public string DisplayName;
        public string BiomeTag;
        public string Summary;
        public int NodeCount;
        public int GateCount;
        public float SunIntensity;
        public float SunPitch;
        public float SunYaw;
        public Color SunTint;
        public float ExposureFixed;
        public float SkyExposure;
        public Color FogColor;
        public float FogDist;
        public Color TerrainColor;
        public Color VergeColor;
        public Color AsphaltColor;
        public float AsphaltSmoothness;
        public Color EdgeColor;
        public Color CenterColor;
        public bool NeonMarkings;
        public float HillScale;
        public bool ShowGreenForest;
        public Vector3[] ControlPoints;
    }

    public static readonly TrackSpec[] Tracks = {
        new TrackSpec {
            DisplayName = "ĐÈO RỪNG THÔNG VEN BIỂN",
            BiomeTag = "RỪNG THÔNG · NẮNG CHIỀU",
            Summary = "Đèo cua gắt chữ U & chữ S ven biển · Rừng thông xanh & biển ngọc",
            NodeCount = 360,
            GateCount = 36,
            SunIntensity = 92000f,
            SunPitch = 38f,
            SunYaw = 318f,
            SunTint = new Color(1.00f, 0.94f, 0.84f, 1f),
            ExposureFixed = 13.35f,
            SkyExposure = 0f,
            FogColor = new Color(0.62f, 0.77f, 0.89f, 1f),
            FogDist = 3200f,
            TerrainColor = new Color(0.42f, 0.62f, 0.30f, 1f),
            VergeColor = new Color(0.46f, 0.43f, 0.35f, 1f),
            AsphaltColor = new Color(0.31f, 0.32f, 0.35f, 1f),
            AsphaltSmoothness = 0.34f,
            EdgeColor = new Color(0.84f, 0.84f, 0.80f, 1f),
            CenterColor = new Color(0.90f, 0.68f, 0.16f, 1f),
            NeonMarkings = false,
            HillScale = 1.0f,
            ShowGreenForest = true,
            ControlPoints = null // Uses baked Track 0 default
        },
        new TrackSpec {
            DisplayName = "HẺM NÚI ĐỎ HOÀNG HÔN",
            BiomeTag = "SA MẠC HẺM NÚI · HOÀNG HÔN",
            Summary = "Cao tốc hẻm núi đá đỏ dựng đứng · Leo dốc cầu vòm 32m trong nắng tà",
            NodeCount = 320,
            GateCount = 32,
            SunIntensity = 76000f,
            SunPitch = 11.5f,
            SunYaw = 232f,
            SunTint = new Color(1.00f, 0.54f, 0.25f, 1f),
            ExposureFixed = 12.85f,
            SkyExposure = -0.35f,
            FogColor = new Color(0.92f, 0.54f, 0.34f, 1f),
            FogDist = 1750f,
            TerrainColor = new Color(0.68f, 0.31f, 0.17f, 1f),
            VergeColor = new Color(0.56f, 0.30f, 0.17f, 1f),
            AsphaltColor = new Color(0.24f, 0.21f, 0.20f, 1f),
            AsphaltSmoothness = 0.26f,
            EdgeColor = new Color(0.94f, 0.72f, 0.24f, 1f),
            CenterColor = new Color(0.95f, 0.46f, 0.14f, 1f),
            NeonMarkings = false,
            HillScale = 1.68f,
            ShowGreenForest = false,
            ControlPoints = new[] {
                new Vector3( 242f,  3.0f,  -85f),
                new Vector3( 252f,  6.0f,   95f),
                new Vector3( 226f, 14.0f,  232f),
                new Vector3( 115f, 24.0f,  265f),
                new Vector3( -25f, 30.0f,  245f), // High red-rock canyon summit ridge!
                new Vector3(-165f, 24.0f,  220f),
                new Vector3(-262f, 15.0f,  155f),
                new Vector3(-288f,  9.5f,    8f),
                new Vector3(-248f,  6.0f, -142f),
                new Vector3(-128f,  4.2f, -242f),
                new Vector3(  22f,  3.2f, -256f),
                new Vector3( 158f,  2.8f, -225f),
                new Vector3( 235f,  2.8f, -162f)
            }
        },
        new TrackSpec {
            DisplayName = "ĐÈO ĐÊM NEON TOUGE",
            BiomeTag = "ĐÊM NEON · STREET DRIFT",
            Summary = "Đèo tối mặt đường ướt phản chiếu đèn đường & mũi tên Neon phát sáng",
            NodeCount = 380,
            GateCount = 38,
            SunIntensity = 520f,
            SunPitch = 52f,
            SunYaw = 125f,
            SunTint = new Color(0.24f, 0.38f, 0.82f, 1f),
            ExposureFixed = 12.85f,
            SkyExposure = -7.2f,
            FogColor = new Color(0.012f, 0.018f, 0.042f, 1f),
            FogDist = 420f,
            TerrainColor = new Color(0.03f, 0.04f, 0.065f, 1f),
            VergeColor = new Color(0.03f, 0.035f, 0.05f, 1f),
            AsphaltColor = new Color(0.025f, 0.03f, 0.042f, 1f),
            AsphaltSmoothness = 0.82f,
            EdgeColor = new Color(0.18f, 4.50f, 3.80f, 1f), // Bright glowing Cyan Neon edge strips
            CenterColor = new Color(4.60f, 2.20f, 0.15f, 1f), // Bright glowing Amber center dashes
            NeonMarkings = true,
            HillScale = 1.25f,
            ShowGreenForest = false,
            ControlPoints = new[] {
                new Vector3( 235f,  2.5f,  -55f),
                new Vector3( 236f,  3.5f,   75f),
                new Vector3( 195f,  6.2f,  195f),
                new Vector3( 122f,  8.5f,  136f),
                new Vector3( 110f, 11.0f,   28f),
                new Vector3(  22f, 14.5f,   46f),
                new Vector3(   8f, 18.0f,  175f),
                new Vector3( -68f, 21.0f,  218f),
                new Vector3(-118f, 23.0f,  132f),
                new Vector3(-192f, 25.0f,  188f),
                new Vector3(-268f, 26.0f,  132f),
                new Vector3(-250f, 22.0f,   18f),
                new Vector3(-148f, 18.0f,  -18f),
                new Vector3(-232f, 14.5f,  -98f),
                new Vector3(-265f, 10.5f, -195f),
                new Vector3(-172f,  7.5f, -242f),
                new Vector3( -92f,  5.5f, -160f),
                new Vector3( -10f,  4.2f, -238f),
                new Vector3(  95f,  3.4f, -182f),
                new Vector3( 175f,  2.8f, -232f),
                new Vector3( 232f,  2.5f, -145f)
            }
        }
    };

    static readonly Dictionary<Renderer, Material> runtimeMatCache = new();
    static GameObject biomePropsRoot;
    static GameObject playerHeadlightRoot;

    public static TrackSpec Get(int index) {
        if (Tracks.Length == 0) return default;
        return Tracks[Mathf.Clamp(index, 0, Tracks.Length - 1)];
    }

    public static Vector3[] SampleClosedCatmullRom(Vector3[] ctrl, int count) {
        int denseCount = count * 10;
        var dense = new Vector3[denseCount];
        float[] cumLen = new float[denseCount + 1];
        int n = ctrl.Length;
        for (int i = 0; i < denseCount; i++) {
            float u = (float)i / denseCount * n;
            int seg = Mathf.FloorToInt(u) % n;
            float t = u - Mathf.FloorToInt(u);
            Vector3 p0 = ctrl[(seg - 1 + n) % n], p1 = ctrl[seg], p2 = ctrl[(seg + 1) % n], p3 = ctrl[(seg + 2) % n];
            dense[i] = 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * (t * t) + (-p0 + 3f * p1 - 3f * p2 + p3) * (t * t * t));
            if (i > 0) cumLen[i] = cumLen[i - 1] + Vector3.Distance(dense[i - 1], dense[i]);
        }
        cumLen[denseCount] = cumLen[denseCount - 1] + Vector3.Distance(dense[denseCount - 1], dense[0]);
        float totalLen = cumLen[denseCount];
        var result = new Vector3[count];
        int cursor = 0;
        for (int i = 0; i < count; i++) {
            float target = (float)i / count * totalLen;
            while (cursor < denseCount - 1 && cumLen[cursor + 1] < target) cursor++;
            Vector3 a = dense[cursor], b = dense[(cursor + 1) % denseCount];
            float alpha = Mathf.Clamp01((target - cumLen[cursor]) / Mathf.Max(0.0001f, cumLen[cursor + 1] - cumLen[cursor]));
            result[i] = Vector3.Lerp(a, b, alpha);
        }
        return result;
    }

    public static void ApplyRuntimeGeometry(Vector3[] route, RaceDirector race, int trackIdx) {
        var spec = Get(trackIdx);
        UpdateStripMesh("Road shoulders", route, 10.7f, 0.005f, worldUvs: true);
        UpdateStripMesh("Coastal asphalt", route, 7.4f, 0.04f, worldUvs: false);
        UpdateRibbon("Combined Road Edges", route, 7.05f, 0.08f, 0.048f, false);
        UpdateRibbon("Combined Center Dashes", route, 0f, 0.075f, 0.049f, true);
        ConformTerrain(route, spec.HillScale);
        RebuildCheckpoints(race, route, spec.GateCount);

        var arch = GameObject.Find("Start finish arch");
        if (arch && route.Length > 4)
            arch.transform.SetPositionAndRotation(route[3], Quaternion.LookRotation(route[4] - route[3], Vector3.up));

        ApplyBiomeAtmosphereAndProps(route, race, spec, trackIdx);
    }

    static Material GetClonedMat(string goName, Shader overrideShader = null) {
        var go = GameObject.Find(goName);
        if (!go || !go.TryGetComponent<Renderer>(out var rend)) return null;
        if (!runtimeMatCache.TryGetValue(rend, out var mat) || !mat) {
            mat = new Material(rend.sharedMaterial) { name = rend.sharedMaterial.name + " (Runtime)" };
            runtimeMatCache[rend] = mat;
            rend.sharedMaterial = mat;
        }
        if (overrideShader && mat.shader != overrideShader) {
            mat.shader = overrideShader;
            HDMaterial.ValidateMaterial(mat);
        }
        return mat;
    }

    static void ApplyBiomeAtmosphereAndProps(Vector3[] route, RaceDirector race, TrackSpec spec, int trackIdx) {
        // 1. Directional sun angle, color & intensity
        foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) {
            if (l.type != LightType.Directional) continue;
            l.transform.rotation = Quaternion.Euler(spec.SunPitch, spec.SunYaw, 0f);
            l.intensity = spec.SunIntensity;
            l.color = spec.SunTint;
        }

        // 2. HDRP Volume (Exposure, Sky exposure, Fog)
        var vol = UnityEngine.Object.FindFirstObjectByType<Volume>();
        if (vol && vol.profile) {
            if (vol.profile.TryGet<Exposure>(out var exp))
                exp.fixedExposure.Override(spec.ExposureFixed);
            if (vol.profile.TryGet<HDRISky>(out var sky)) {
                sky.exposure.Override(spec.SkyExposure);
                sky.multiplier.Override(trackIdx == 2 ? 0.015f : 1.0f);
            }
            if (vol.profile.TryGet<Fog>(out var fog)) {
                fog.albedo.Override(spec.FogColor);
                fog.meanFreePath.Override(spec.FogDist);
            }
            if (vol.profile.TryGet<ColorAdjustments>(out var ca))
                ca.postExposure.Override(trackIdx == 2 ? -0.45f : 0f);
        }

        // 3. Terrain, Asphalt, Verge & Markings colors/roughness
        var mLand = GetClonedMat("Coastal land");
        if (mLand) {
            mLand.SetColor("_BaseColor", spec.TerrainColor);
            mLand.SetFloat("_Smoothness", trackIdx == 2 ? 0.22f : 0.12f);
        }
        var mVerge = GetClonedMat("Road shoulders");
        if (mVerge) mVerge.SetColor("_BaseColor", spec.VergeColor);

        var mAsp = GetClonedMat("Coastal asphalt");
        if (mAsp) {
            mAsp.SetColor("_BaseColor", spec.AsphaltColor);
            mAsp.SetFloat("_Smoothness", spec.AsphaltSmoothness);
        }

        var unlit = Shader.Find("HDRP/Unlit");
        var lit = Shader.Find("HDRP/Lit");
        var mEdge = GetClonedMat("Combined Road Edges", spec.NeonMarkings ? unlit : lit);
        if (mEdge) {
            if (spec.NeonMarkings) mEdge.SetColor("_UnlitColor", spec.EdgeColor);
            else mEdge.SetColor("_BaseColor", spec.EdgeColor);
        }
        var mDash = GetClonedMat("Combined Center Dashes", spec.NeonMarkings ? unlit : lit);
        if (mDash) {
            if (spec.NeonMarkings) mDash.SetColor("_UnlitColor", spec.CenterColor);
            else mDash.SetColor("_BaseColor", spec.CenterColor);
        }

        // 4. Forest & Roadside Foliage
        var forest = GameObject.Find("Coastal pine forest");
        if (forest) {
            foreach (var r in forest.GetComponentsInChildren<Renderer>(true))
                r.enabled = spec.ShowGreenForest;
        }
        if (race && race.TryGetComponent<RoadsideVegetation>(out var veg)) {
            veg.enableGreenFoliage = spec.ShowGreenForest;
            veg.RebuildForRoute();
        }

        // 5. Biome-specific 3D Scenery Props & Night Headlights
        if (biomePropsRoot) UnityEngine.Object.Destroy(biomePropsRoot);
        if (trackIdx == 1) BuildRedCanyonRocks(route, lit);
        else if (trackIdx == 2) BuildNeonNightProps(route, lit, unlit);

        EnsureNightHeadlights(race ? race.cars[0] : null, trackIdx == 2);
    }

    static Mesh rockFacetMesh, mesaFacetMesh;

    static Mesh BuildCraggyRockMesh(int seed, bool isMesa) {
        var baseMesh = new Mesh { name = isMesa ? "CanyonMesaMesh" : "CanyonRockMesh" };
        // Build sculpted craggy polyhedron from an icosphere/grid lattice with organic canyon strata displacement.
        int segLon = 10, segLat = 6;
        var verts = new List<Vector3>();
        var tris = new List<int>();
        var rng = new System.Random(seed);
        float rx = seed * 0.13f;

        for (int il = 0; il <= segLat; il++) {
            float v = (float)il / segLat; // 0 bottom -> 1 top
            float phi = v * Mathf.PI;
            for (int io = 0; io <= segLon; io++) {
                float u = (float)io / segLon;
                float theta = u * Mathf.PI * 2f;
                float sinPhi = Mathf.Sin(phi);
                Vector3 dir = new(Mathf.Cos(theta) * sinPhi, -Mathf.Cos(phi), Mathf.Sin(theta) * sinPhi);
                float n = Mathf.PerlinNoise(dir.x * 1.8f + rx, dir.z * 1.8f + dir.y * 2.2f);
                float r = isMesa
                    ? Mathf.Lerp(1.05f, 0.72f, v) * (0.78f + n * 0.42f)
                    : 0.68f + n * 0.56f;
                Vector3 p = new(dir.x * r, (isMesa ? Mathf.Clamp(dir.y, -0.8f, 0.65f) : dir.y * r), dir.z * r);
                if (isMesa && v > 0.72f) p.y = 0.58f + (n - 0.5f) * 0.12f; // Flat canyon mesa plateau!
                verts.Add(p);
            }
        }
        int stride = segLon + 1;
        for (int il = 0; il < segLat; il++) {
            for (int io = 0; io < segLon; io++) {
                int a = il * stride + io;
                int b = a + 1;
                int c = a + stride;
                int d = c + 1;
                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(b); tris.Add(d); tris.Add(c);
            }
        }
        // Split triangles for crisp chiseled flat-faceted rock normals!
        var flatVerts = new Vector3[tris.Count];
        var flatTris = new int[tris.Count];
        for (int i = 0; i < tris.Count; i++) {
            flatVerts[i] = verts[tris[i]];
            flatTris[i] = i;
        }
        baseMesh.vertices = flatVerts;
        baseMesh.triangles = flatTris;
        baseMesh.RecalculateNormals();
        baseMesh.RecalculateBounds();
        return baseMesh;
    }

    static void BuildRedCanyonRocks(Vector3[] route, Shader lit) {
        biomePropsRoot = new GameObject("Biome_RedCanyonProps");
        if (!rockFacetMesh) rockFacetMesh = BuildCraggyRockMesh(11, false);
        if (!mesaFacetMesh) mesaFacetMesh = BuildCraggyRockMesh(29, true);

        var matRock = new Material(lit) { name = "Red Canyon Sandstone" };
        matRock.SetColor("_BaseColor", new Color(0.58f, 0.23f, 0.13f));
        matRock.SetFloat("_Smoothness", 0.06f);
        HDMaterial.ValidateMaterial(matRock);

        var matMesa = new Material(lit) { name = "Red Canyon Mesa" };
        matMesa.SetColor("_BaseColor", new Color(0.46f, 0.18f, 0.11f));
        matMesa.SetFloat("_Smoothness", 0.05f);
        HDMaterial.ValidateMaterial(matMesa);

        var rng = new System.Random(704);
        var terrain = GameObject.Find("Coastal land")?.GetComponent<Collider>();
        for (int i = 0; i < route.Length; i += 3) {
            Vector3 p = route[i];
            Vector3 fwd = (route[(i + 1) % route.Length] - p).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, fwd).normalized;
            int s = (i % 2 == 0) ? 1 : -1;
            float dist = 16f + (float)rng.NextDouble() * 36f;
            Vector3 sample = p + side * (s * dist);
            float y = p.y;
            if (terrain && terrain.Raycast(new Ray(sample + Vector3.up * 60f, Vector3.down), out var hit, 130f))
                y = hit.point.y;

            bool isMesa = rng.NextDouble() < 0.40;
            var go = new GameObject(isMesa ? "CanyonMesa" : "CanyonRock", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(biomePropsRoot.transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = isMesa ? mesaFacetMesh : rockFacetMesh;
            float w = isMesa ? Mathf.Lerp(7.5f, 16f, (float)rng.NextDouble()) : Mathf.Lerp(3.2f, 7.5f, (float)rng.NextDouble());
            float h = isMesa ? Mathf.Lerp(9f, 24f, (float)rng.NextDouble()) : Mathf.Lerp(2.4f, 6.4f, (float)rng.NextDouble());
            go.transform.position = new Vector3(sample.x, y + h * 0.25f, sample.z);
            go.transform.rotation = Quaternion.Euler((float)rng.NextDouble() * 8f - 4f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 8f - 4f);
            go.transform.localScale = new Vector3(w, h, w * Mathf.Lerp(0.75f, 1.35f, (float)rng.NextDouble()));
            go.GetComponent<MeshRenderer>().sharedMaterial = isMesa ? matMesa : matRock;
        }
    }

    static void BuildNeonNightProps(Vector3[] route, Shader lit, Shader unlit) {
        biomePropsRoot = new GameObject("Biome_NeonTougeProps");
        var matPole = new Material(lit) { name = "Touge Lamp Pole" };
        matPole.SetColor("_BaseColor", new Color(0.10f, 0.11f, 0.14f));
        matPole.SetFloat("_Metallic", 0.7f);
        HDMaterial.ValidateMaterial(matPole);

        var matLamp = new Material(unlit) { name = "Touge Streetlight Glow" };
        matLamp.SetColor("_UnlitColor", new Color(1.8f, 2.4f, 3.2f));
        HDMaterial.ValidateMaterial(matLamp);

        var matChevronCyan = new Material(unlit) { name = "Neon Chevron Cyan" };
        matChevronCyan.SetColor("_UnlitColor", new Color(0.15f, 2.4f, 2.1f));
        HDMaterial.ValidateMaterial(matChevronCyan);

        var matChevronPink = new Material(unlit) { name = "Neon Chevron Magenta" };
        matChevronPink.SetColor("_UnlitColor", new Color(2.6f, 0.25f, 0.95f));
        HDMaterial.ValidateMaterial(matChevronPink);

        int n = route.Length;
        for (int i = 0; i < n; i += 5) {
            Vector3 p = route[i];
            Vector3 dPrev = (p - route[(i - 2 + n) % n]).normalized;
            Vector3 dNext = (route[(i + 2) % n] - p).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, dNext).normalized;
            float turnAngle = Vector3.SignedAngle(dPrev, dNext, Vector3.up);

            // Overhead Streetlight poles alternating sides
            int poleSide = ((i / 5) % 2 == 0) ? 1 : -1;
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.Destroy(pole.GetComponent<Collider>());
            pole.transform.SetParent(biomePropsRoot.transform, false);
            pole.transform.position = p + side * (poleSide * 10.4f) + Vector3.up * 3.8f;
            pole.transform.localScale = new Vector3(0.22f, 7.6f, 0.22f);
            pole.GetComponent<MeshRenderer>().sharedMaterial = matPole;

            var arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.Destroy(arm.GetComponent<Collider>());
            arm.transform.SetParent(biomePropsRoot.transform, false);
            arm.transform.position = p + side * (poleSide * 8.6f) + Vector3.up * 7.5f;
            arm.transform.rotation = Quaternion.LookRotation(dNext, Vector3.up);
            arm.transform.localScale = new Vector3(3.8f, 0.16f, 0.24f);
            arm.GetComponent<MeshRenderer>().sharedMaterial = matPole;

            var lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.Destroy(lamp.GetComponent<Collider>());
            lamp.transform.SetParent(biomePropsRoot.transform, false);
            lamp.transform.position = p + side * (poleSide * 7.1f) + Vector3.up * 7.36f;
            lamp.transform.rotation = Quaternion.LookRotation(dNext, Vector3.up);
            lamp.transform.localScale = new Vector3(0.95f, 0.12f, 0.38f);
            lamp.GetComponent<MeshRenderer>().sharedMaterial = matLamp;

            // Point Light illuminating road pools on every 3rd streetlight
            if (i % 15 == 0) {
                var pl = new GameObject("TougeLampLight");
                pl.transform.SetParent(biomePropsRoot.transform, false);
                pl.transform.position = lamp.transform.position - Vector3.up * 0.4f;
                var light = pl.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = (i % 30 == 0) ? new Color(0.45f, 0.90f, 1f) : new Color(1.0f, 0.85f, 0.65f);
                light.intensity = 65000f;
                light.range = 36f;
                light.shadows = LightShadows.None;
            }

            // Sharp Corner Glowing Neon Drift Chevrons on outside of sharp turns!
            if (Mathf.Abs(turnAngle) > 4.2f) {
                float outerSide = turnAngle > 0f ? -10.3f : 10.3f;
                var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
                UnityEngine.Object.Destroy(board.GetComponent<Collider>());
                board.transform.SetParent(biomePropsRoot.transform, false);
                board.transform.position = p + side * outerSide + Vector3.up * 1.45f;
                board.transform.rotation = Quaternion.LookRotation(-dNext, Vector3.up);
                board.transform.localScale = new Vector3(1.65f, 0.95f, 0.12f);
                board.GetComponent<MeshRenderer>().sharedMaterial = matPole;

                var glow = GameObject.CreatePrimitive(PrimitiveType.Cube);
                UnityEngine.Object.Destroy(glow.GetComponent<Collider>());
                glow.transform.SetParent(board.transform, false);
                glow.transform.localPosition = new Vector3(0f, 0f, -0.55f);
                glow.transform.localScale = new Vector3(0.84f, 0.72f, 0.25f);
                glow.GetComponent<MeshRenderer>().sharedMaterial = Mathf.Abs(turnAngle) > 8f ? matChevronPink : matChevronCyan;
            }
        }
    }

    static void EnsureNightHeadlights(CarController playerCar, bool enabled) {
        if (!playerCar) return;
        if (!playerHeadlightRoot) {
            playerHeadlightRoot = new GameObject("NightHeadlightBeams");
            playerHeadlightRoot.transform.SetParent(playerCar.transform, false);
            for (int s = -1; s <= 1; s += 2) {
                var go = new GameObject("Beam_" + s);
                go.transform.SetParent(playerHeadlightRoot.transform, false);
                go.transform.localPosition = new Vector3(s * 0.68f, 0.54f, 2.08f);
                go.transform.localRotation = Quaternion.Euler(7f, s * 2f, 0f);
                var sp = go.AddComponent<Light>();
                sp.type = LightType.Spot;
                sp.spotAngle = 72f;
                sp.innerSpotAngle = 32f;
                sp.range = 105f;
                sp.intensity = 450000f;
                sp.color = new Color(0.92f, 0.97f, 1.0f);
                sp.shadows = LightShadows.None;
            }
        }
        playerHeadlightRoot.SetActive(enabled);
    }

    static void UpdateStripMesh(string goName, Vector3[] route, float halfWidth, float elevation, bool worldUvs) {
        var go = GameObject.Find(goName);
        if (!go || !go.TryGetComponent<MeshFilter>(out var mf) || !mf.sharedMesh) return;
        var mesh = mf.sharedMesh;
        int n = route.Length;
        var v = new Vector3[(n + 1) * 2];
        var uv = new Vector2[v.Length];
        var tris = new int[n * 6];
        float dist = 0f;
        for (int i = 0; i <= n; i++) {
            int k = i % n;
            if (i > 0) dist += Vector3.Distance(route[(i - 1) % n], route[k]);
            Vector3 dir = route[(k + 1) % n] - route[(k - 1 + n) % n];
            Vector3 side = Vector3.Cross(Vector3.up, dir).normalized;
            v[i * 2] = route[k] - side * halfWidth + Vector3.up * elevation;
            v[i * 2 + 1] = route[k] + side * halfWidth + Vector3.up * elevation;
            uv[i * 2] = worldUvs ? new Vector2(v[i * 2].x / 1500f + 0.5f, v[i * 2].z / 1500f + 0.5f) : new Vector2(0f, dist / 4f);
            uv[i * 2 + 1] = worldUvs ? new Vector2(v[i * 2 + 1].x / 1500f + 0.5f, v[i * 2 + 1].z / 1500f + 0.5f) : new Vector2(1f, dist / 4f);
            if (i < n) {
                int a = i * 2, t = i * 6;
                tris[t] = a; tris[t + 1] = a + 2; tris[t + 2] = a + 1;
                tris[t + 3] = a + 1; tris[t + 4] = a + 2; tris[t + 5] = a + 3;
            }
        }
        mesh.Clear();
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.vertices = v;
        mesh.triangles = tris;
        mesh.uv = uv;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (go.TryGetComponent<MeshCollider>(out var mc)) { mc.sharedMesh = null; mc.sharedMesh = mesh; }
    }

    static void UpdateRibbon(string name, Vector3[] route, float offsetSide, float halfW, float yOffset, bool dashed) {
        var go = GameObject.Find(name);
        if (!go || !go.TryGetComponent<MeshFilter>(out var mf) || !mf.sharedMesh) return;
        var mesh = mf.sharedMesh;
        var verts = new List<Vector3>();
        var tris = new List<int>();
        int n = route.Length;
        for (int s = (offsetSide == 0f ? 0 : -1); s <= (offsetSide == 0f ? 0 : 1); s += 2) {
            for (int i = 0; i < n; i++) {
                if (dashed && i % 2 == 1) continue;
                int j = (i + 1) % n;
                Vector3 sA = Vector3.Cross(Vector3.up, route[(i + 1) % n] - route[(i - 1 + n) % n]).normalized;
                Vector3 sB = Vector3.Cross(Vector3.up, route[(j + 1) % n] - route[(j - 1 + n) % n]).normalized;
                Vector3 cA = route[i] + sA * (s * offsetSide) + Vector3.up * yOffset;
                Vector3 cB = route[j] + sB * (s * offsetSide) + Vector3.up * yOffset;
                if (dashed) cB = Vector3.Lerp(cA, cB, 0.65f);
                int v = verts.Count;
                verts.Add(cA - sA * halfW); verts.Add(cA + sA * halfW);
                verts.Add(cB - sB * halfW); verts.Add(cB + sB * halfW);
                tris.Add(v); tris.Add(v + 2); tris.Add(v + 1);
                tris.Add(v + 1); tris.Add(v + 2); tris.Add(v + 3);
            }
        }
        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    static void ConformTerrain(Vector3[] route, float hillScale) {
        var land = GameObject.Find("Coastal land");
        if (!land || !land.TryGetComponent<MeshFilter>(out var mf) || !mf.sharedMesh) return;
        var mesh = mf.sharedMesh;
        var v = mesh.vertices;
        if (v == null || v.Length == 0) return;
        for (int i = 0; i < v.Length; i++) {
            float x = v[i].x, z = v[i].z;
            float nearest2 = float.MaxValue, roadY = 2f;
            for (int r = 0; r < route.Length; r += 2) {
                float dx = x - route[r].x, dz = z - route[r].z;
                float d2 = dx * dx + dz * dz;
                if (d2 < nearest2) { nearest2 = d2; roadY = route[r].y; }
            }
            float nearest = Mathf.Sqrt(nearest2);
            float hills = (Mathf.PerlinNoise((x + 2000f) * 0.003f, (z + 2000f) * 0.003f) * 34f
                        + Mathf.PerlinNoise(x * 0.014f + 50f, z * 0.014f + 50f) * 5.5f) * hillScale;
            float h = Mathf.Lerp(roadY - 0.22f, Mathf.Max(roadY + 1.5f, hills), Mathf.SmoothStep(0f, 1f, (nearest - 12f) / 62f));
            float coast = Mathf.SmoothStep(0f, 1f, (x - 285f) / 120f);
            v[i].y = Mathf.Lerp(h, -8f, coast);
        }
        mesh.vertices = v;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (land.TryGetComponent<MeshCollider>(out var mc)) { mc.sharedMesh = null; mc.sharedMesh = mesh; }
    }

    static void RebuildCheckpoints(RaceDirector race, Vector3[] route, int gateCount) {
        if (!race) return;
        if (race.gates != null) {
            for (int i = 0; i < race.gates.Length; i++)
                if (race.gates[i]) UnityEngine.Object.Destroy(race.gates[i].gameObject);
        }
        var existingParent = GameObject.Find("COAST / gates");
        Transform parent = existingParent ? existingParent.transform : race.transform;
        var list = new List<Transform>();
        int step = Mathf.Max(4, route.Length / gateCount);
        Material poleMat = race.gateIdle;
        for (int n = step; n < route.Length - 2 && list.Count < gateCount; n += step) {
            Vector3 p = route[n];
            Vector3 dir = (route[(n + 1) % route.Length] - p).normalized;
            var gate = new GameObject($"Checkpoint {list.Count + 1}");
            gate.transform.SetParent(parent, false);
            gate.transform.SetPositionAndRotation(p, Quaternion.LookRotation(dir, Vector3.up));
            for (int s = -1; s <= 1; s += 2) {
                var pylon = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pylon.name = "Pylon";
                UnityEngine.Object.Destroy(pylon.GetComponent<Collider>());
                pylon.transform.SetParent(gate.transform, false);
                pylon.transform.localPosition = new Vector3(s * 10.6f, 1.5f, 0f);
                pylon.transform.localScale = new Vector3(0.32f, 3.0f, 0.32f);
                if (poleMat) pylon.GetComponent<Renderer>().sharedMaterial = poleMat;
            }
            list.Add(gate.transform);
        }
        race.gates = list.ToArray();
    }
}
}
