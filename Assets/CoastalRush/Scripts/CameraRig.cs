using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Unity.Cinemachine;

namespace CoastalRush {
public class CameraRig : MonoBehaviour {
    public Transform vehicle;
    public CarController car;
    public CinemachineCamera chase;
    public CinemachineThirdPersonFollow follow;
    public bool hood;

    float yaw;
    float cabinSway;
    Vector3 chaseDamping;
    GameObject cabinFrame;
    Mesh frameMesh, frameTrimMesh, mirrorStemMesh, mirrorHousingMesh, mirrorGlassMesh;
    Material frameMaterial, trimMaterial, mirrorMaterial;
    readonly System.Collections.Generic.List<Renderer> cabinOccluders = new System.Collections.Generic.List<Renderer>();
    readonly System.Collections.Generic.List<bool> originalVisibility = new System.Collections.Generic.List<bool>();

    void Start() {
        yaw = vehicle.eulerAngles.y;
        chaseDamping = new Vector3(0.05f, 0.14f, 0.06f);
        var mainCamera = Camera.main;
        if (mainCamera && mainCamera.TryGetComponent<HDAdditionalCameraData>(out var hdCamera)) {
            hdCamera.antialiasing = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing;
            hdCamera.TAAQuality = HDAdditionalCameraData.TAAQualityLevel.High;
            hdCamera.taaSharpenMode = HDAdditionalCameraData.TAASharpenMode.ContrastAdaptiveSharpening;
            hdCamera.taaSharpenStrength = 0.58f;
            hdCamera.taaMotionVectorRejection = 0.2f;
            hdCamera.taaAntiHistoryRinging = true;
        }
        foreach (var r in vehicle.GetComponentsInChildren<Renderer>(true)) {
            if (r.name == "BodyWindshield" || r.name == "BodyWindshieldGasket" || r.name.StartsWith("BodyWindshieldWipers") ||
                r.name == "BodyRoofPanel" || r.name == "InteriorPillar" || r.name.StartsWith("InteriorSeats")) {
                cabinOccluders.Add(r);
                originalVisibility.Add(r.enabled);
            }
        }
        CreateCabinFrame();
        if (car && !car.GetComponent<DriverHands>()) car.gameObject.AddComponent<DriverHands>();
    }

    void LateUpdate() {
        if (!vehicle || !car) return;

        bool characterShowcase = !hood && car.race && car.race.IsCharacterTabOpen;
        bool trackShowcase = !hood && !characterShowcase && car.race && car.race.IsTrackTabOpen;
        bool garageShowcase = !hood && !characterShowcase && !trackShowcase && car.race && car.race.IsGarageOpen;
        bool titleIdle = !hood && !characterShowcase && !trackShowcase && !garageShowcase && car.race && car.race.state == RaceDirector.State.Title;
        float chaseHeading = vehicle.eulerAngles.y;
        float speed = car.Speed;
        float drift = car.DriftAmount;

        if (characterShowcase) {
            chaseHeading = 165f + Mathf.Sin(Time.unscaledTime * 0.55f) * 32f;
        } else if (trackShowcase) {
            chaseHeading = vehicle.eulerAngles.y + 18f + Mathf.Sin(Time.unscaledTime * 0.25f) * 22f;
        } else if (garageShowcase) {
            chaseHeading = vehicle.eulerAngles.y + 132f + Time.unscaledTime * 20f;
        } else if (titleIdle) {
            chaseHeading += Mathf.Sin(Time.unscaledTime * 0.24f) * 18f - 14f;
        } else if (!hood && car.body && drift > 0.02f) {
            Vector3 velocity = car.body.linearVelocity;
            if (velocity.sqrMagnitude > 9f) {
                float travelHeading = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;
                float driftAngle = Mathf.Clamp(Mathf.DeltaAngle(chaseHeading, travelHeading), -44f, 44f);
                chaseHeading += driftAngle * drift * 0.72f;
            }
        }

        bool menuPreview = titleIdle || garageShowcase || characterShowcase || trackShowcase;
        float dt = menuPreview ? Time.unscaledDeltaTime : Time.deltaTime;
        float yawFollowRate = (garageShowcase || characterShowcase || trackShowcase) ? 5.5f : (titleIdle ? 2.4f : Mathf.Lerp(5.5f, 8.5f, Mathf.Clamp01(speed / 180f)));
        yaw = Mathf.LerpAngle(yaw, chaseHeading, 1f - Mathf.Exp(-yawFollowRate * dt));

        float swayTarget = hood ? car.Steering * Mathf.Clamp01(speed / 55f) : 0f;
        cabinSway = Mathf.Lerp(cabinSway, swayTarget, 1f - Mathf.Exp(-4f * Time.deltaTime));

        float speedShake = !hood && speed > 140f ? Mathf.InverseLerp(140f, 300f, speed) * 0.012f : 0f;
        Vector3 shakeOffset = speedShake > 0f
            ? new Vector3((Mathf.PerlinNoise(Time.time * 24f, 0f) - 0.5f) * speedShake,
                          (Mathf.PerlinNoise(0f, Time.time * 28f) - 0.5f) * speedShake, 0f)
            : Vector3.zero;

        Vector3 baseTarget = characterShowcase
            ? GarageShowroom.BayOrigin + new Vector3(0f, 0.96f, 0f)
            : vehicle.position + vehicle.up * (hood ? 0.94f : (trackShowcase ? 3.5f : (garageShowcase ? 0.78f : (titleIdle ? 1.08f : 0.96f))))
                + vehicle.forward * (hood ? 0.30f : (garageShowcase ? 0.15f : 0.12f))
                - vehicle.right * (hood ? cabinSway * 0.025f : 0f);

        float pitch = hood ? 2f : (characterShowcase ? 5.5f : (trackShowcase ? 21f : (garageShowcase ? 9.5f : (titleIdle ? 9.5f : Mathf.Lerp(8.5f, 6.0f, Mathf.Clamp01(speed / 240f))))));
        Quaternion targetRot = hood
            ? vehicle.rotation * Quaternion.Euler(2f, cabinSway * 0.9f, -cabinSway * 0.65f)
            : Quaternion.Euler(pitch, yaw, 0f);

        if (characterShowcase) {
            baseTarget -= (targetRot * Vector3.right) * 0.58f;
        } else if (garageShowcase) {
            baseTarget -= (targetRot * Vector3.right) * 1.15f;
        } else if (trackShowcase) {
            baseTarget -= (targetRot * Vector3.right) * 2.8f;
        }

        transform.position = baseTarget + shakeOffset;
        transform.rotation = targetRot;

        follow.Damping = (hood || garageShowcase || characterShowcase || trackShowcase) ? Vector3.zero : chaseDamping;
        follow.CameraDistance = hood ? 0f : (characterShowcase ? 2.65f : (trackShowcase ? 17.5f : (garageShowcase ? 5.65f : (titleIdle ? 6.55f + Mathf.Sin(Time.unscaledTime * 0.35f) * 0.25f : Mathf.Lerp(5.45f, 6.25f, Mathf.Clamp01(speed / 300f)) + drift * 0.35f))));
        follow.ShoulderOffset = new Vector3(0f, hood ? 0f : ((characterShowcase || trackShowcase) ? 0f : 0.42f), 0f);
        follow.VerticalArmLength = hood ? 0f : ((characterShowcase || trackShowcase) ? 0f : 0.26f);

        var lens = chase.Lens;
        float targetFov = hood ? 73f : (characterShowcase ? 42f : (trackShowcase ? 58f : (garageShowcase ? 44f : (titleIdle ? 55f : Mathf.Lerp(59f, 79f, Mathf.Clamp01(speed / 290f)) + drift * 2.5f))));
        lens.FieldOfView = Mathf.Lerp(lens.FieldOfView, targetFov, 1f - Mathf.Exp(-7f * dt));
        lens.NearClipPlane = hood ? 0.025f : 0.1f;
        chase.Lens = lens;

        if (car.HasCustomModel) {
            for (int i = 0; i < cabinOccluders.Count; i++)
                if (cabinOccluders[i] && cabinOccluders[i].enabled) cabinOccluders[i].enabled = false;
            var customBody = vehicle.Find("CustomCarBody");
            if (customBody) {
                var cg = customBody.Find("CanopyGlass");
                if (cg && cg.TryGetComponent<Renderer>(out var cgr)) cgr.enabled = !hood;
            }
        } else {
            for (int i = 0; i < cabinOccluders.Count; i++)
                if (cabinOccluders[i]) cabinOccluders[i].enabled = originalVisibility[i] && !hood;
        }
        if (cabinFrame && cabinFrame.activeSelf != hood) cabinFrame.SetActive(hood);
    }

    void CreateCabinFrame() {
        Vector2[] points = {
            new(-.98f,.82f), new(-.96f,1.08f), new(-.93f,1.25f), new(-.90f,1.32f), new(-.85f,1.37f),
            new(-.78f,1.40f), new(-.66f,1.42f), new(-.45f,1.43f), new(0,1.44f), new(.45f,1.43f),
            new(.66f,1.42f), new(.78f,1.40f), new(.85f,1.37f), new(.90f,1.32f), new(.93f,1.25f),
            new(.96f,1.08f), new(.98f,.82f)
        };
        const int divisions = 4;
        int samples = (points.Length - 1) * divisions + 1;
        var vertices = new Vector3[samples * 2];
        var trimVertices = new Vector3[vertices.Length];
        var normals = new Vector3[vertices.Length];
        var uv = new Vector2[vertices.Length];
        var triangles = new int[(samples - 1) * 12];
        for (int i = 0; i < samples; i++) {
            int k = Mathf.Min(i / divisions, points.Length - 2);
            float t = i == samples - 1 ? 1f : (i % divisions) / (float)divisions;
            Vector2 a = points[Mathf.Max(0, k - 1)], b = points[k], c = points[k + 1], d = points[Mathf.Min(points.Length - 1, k + 2)];
            Vector2 p = 0.5f * ((2f * b) + (-a + c) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (-a + 3f * b - 3f * c + d) * t * t * t);
            float side = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.65f, 0.95f, Mathf.Abs(p.x)));
            float dx = Mathf.Sign(p.x) * 0.8f * side, dy = 0.8f * (1f - side * 0.65f);
            float z = Mathf.Lerp(1.10f, 0.99f, Mathf.InverseLerp(0.82f, 1.44f, p.y));
            float drop = 0.075f * Mathf.InverseLerp(0.82f, 1.35f, p.y);
            vertices[2 * i] = new Vector3(p.x, p.y - drop, z);
            vertices[2 * i + 1] = new Vector3(p.x + dx, p.y + dy - drop, z + 0.03f);
            trimVertices[2 * i] = new Vector3(p.x, p.y - drop, z - 0.004f);
            trimVertices[2 * i + 1] = new Vector3(p.x + Mathf.Sign(p.x) * 0.014f * side, p.y + 0.014f * (1f - side * 0.7f) - drop, z - 0.004f);
            normals[2 * i] = normals[2 * i + 1] = Vector3.back;
            uv[2 * i] = new Vector2(i * 0.1f, 0f);
            uv[2 * i + 1] = new Vector2(i * 0.1f, 1f);
            if (i == samples - 1) continue;
            int v = 2 * i, j = i * 12;
            triangles[j] = v; triangles[j + 1] = v + 1; triangles[j + 2] = v + 2;
            triangles[j + 3] = v + 1; triangles[j + 4] = v + 3; triangles[j + 5] = v + 2;
            triangles[j + 6] = v + 2; triangles[j + 7] = v + 1; triangles[j + 8] = v;
            triangles[j + 9] = v + 2; triangles[j + 10] = v + 3; triangles[j + 11] = v + 1;
        }
        frameMesh = new Mesh { name = "Rounded cabin frame", vertices = vertices, normals = normals, uv = uv, triangles = triangles };
        frameMesh.RecalculateBounds();
        cabinFrame = new GameObject("Rounded cabin frame");
        cabinFrame.transform.SetParent(vehicle, false);
        cabinFrame.AddComponent<MeshFilter>().sharedMesh = frameMesh;
        var r = cabinFrame.AddComponent<MeshRenderer>();
        frameMaterial = new Material(Shader.Find("HDRP/Lit"));
        frameMaterial.SetColor("_BaseColor", new Color(0.014f, 0.017f, 0.021f));
        frameMaterial.SetFloat("_Smoothness", 0.15f);
        r.sharedMaterial = frameMaterial;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;

        frameTrimMesh = new Mesh { name = "Windscreen edge trim", vertices = trimVertices, normals = normals, uv = uv, triangles = triangles };
        frameTrimMesh.RecalculateBounds();
        trimMaterial = new Material(Shader.Find("HDRP/Lit"));
        trimMaterial.SetColor("_BaseColor", new Color(0.055f, 0.06f, 0.065f));
        trimMaterial.SetFloat("_Smoothness", 0.38f);
        var trim = new GameObject("Windscreen edge trim");
        trim.transform.SetParent(cabinFrame.transform, false);
        trim.AddComponent<MeshFilter>().sharedMesh = frameTrimMesh;
        var tr = trim.AddComponent<MeshRenderer>();
        tr.sharedMaterial = trimMaterial;
        tr.shadowCastingMode = ShadowCastingMode.Off;
        tr.receiveShadows = false;

        mirrorMaterial = new Material(Shader.Find("HDRP/Lit"));
        mirrorMaterial.SetColor("_BaseColor", new Color(0.055f, 0.075f, 0.085f));
        mirrorMaterial.SetFloat("_Smoothness", 0.78f);
        mirrorStemMesh = CreateRoundedPanel("Mirror mount", new Vector3(0.28f, 1.325f, 0.974f), 0.034f, 0.10f, 0.012f, frameMaterial);
        mirrorHousingMesh = CreateRoundedPanel("Mirror housing", new Vector3(0.28f, 1.245f, 0.965f), 0.33f, 0.09f, 0.035f, frameMaterial);
        mirrorGlassMesh = CreateRoundedPanel("Mirror glass", new Vector3(0.28f, 1.245f, 0.956f), 0.294f, 0.059f, 0.024f, mirrorMaterial);
        cabinFrame.SetActive(false);
    }

    Mesh CreateRoundedPanel(string name, Vector3 center, float width, float height, float radius, Material material) {
        const int steps = 5;
        int count = steps * 4;
        var vertices = new Vector3[count + 1];
        var normals = new Vector3[vertices.Length];
        var triangles = new int[count * 6];
        vertices[0] = center;
        normals[0] = Vector3.back;
        for (int i = 0; i < count; i++) {
            int corner = i / steps;
            float angle = (corner * 90f + (i % steps) * 90f / (steps - 1)) * Mathf.Deg2Rad;
            float sx = corner == 0 || corner == 3 ? 1 : -1, sy = corner < 2 ? 1 : -1;
            vertices[i + 1] = center + new Vector3(sx * (width * 0.5f - radius) + Mathf.Cos(angle) * radius, sy * (height * 0.5f - radius) + Mathf.Sin(angle) * radius, 0);
            normals[i + 1] = Vector3.back;
            int j = i * 6, next = (i + 1) % count + 1;
            triangles[j] = 0; triangles[j + 1] = i + 1; triangles[j + 2] = next;
            triangles[j + 3] = 0; triangles[j + 4] = next; triangles[j + 5] = i + 1;
        }
        var mesh = new Mesh { name = name, vertices = vertices, normals = normals, triangles = triangles };
        mesh.RecalculateBounds();
        var panel = new GameObject(name);
        panel.transform.SetParent(cabinFrame.transform, false);
        panel.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = panel.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return mesh;
    }

    void OnDisable() {
        for (int i = 0; i < cabinOccluders.Count; i++)
            if (cabinOccluders[i]) cabinOccluders[i].enabled = originalVisibility[i];
        if (cabinFrame) cabinFrame.SetActive(false);
    }

    void OnDestroy() {
        if (cabinFrame) Destroy(cabinFrame);
        if (frameMesh) Destroy(frameMesh);
        if (frameTrimMesh) Destroy(frameTrimMesh);
        if (mirrorStemMesh) Destroy(mirrorStemMesh);
        if (mirrorHousingMesh) Destroy(mirrorHousingMesh);
        if (mirrorGlassMesh) Destroy(mirrorGlassMesh);
        if (frameMaterial) Destroy(frameMaterial);
        if (trimMaterial) Destroy(trimMaterial);
        if (mirrorMaterial) Destroy(mirrorMaterial);
    }
}
}
