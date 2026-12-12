using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CoastalRush {
/// <summary>
/// Dedicated 3D luxury coastal garage bay and character showcase podium:
/// rotating turntable, glowing ceiling LEDs, full-body sculpted drivers with unique silhouettes/gear,
/// and visible stage-specific tuning parts ("đồ độ") on vehicles.
/// </summary>
public sealed class GarageShowroom : MonoBehaviour {
    public static readonly Vector3 BayOrigin = new Vector3(580f, 38f, -45f);
    public Transform CarAnchor { get; private set; }
    public Transform DriverPodiumAnchor { get; private set; }

    GameObject bayRoot, driverRoot, turntableRing, ponytailObj, hansCollarObj, scarfObj, helmetWingObj, chestStripeObj;
    Material matFloor, matWall, matTurntable, matLedWhite, matLedAccent, matMetal, matTireRubber;
    Material matSuit, matSuitSecondary, matHelmet, matVisor, matUpCarbon, matUpAccent, matGloves, matHair;
    readonly List<Renderer> suitMainRends = new List<Renderer>();
    readonly List<Renderer> suitAccentRends = new List<Renderer>();

    public void EnsureBuilt() {
        if (bayRoot) return;

        bayRoot = new GameObject("Coastal Tuning Garage Bay");
        bayRoot.transform.position = BayOrigin;

        var lit = Shader.Find("HDRP/Lit");
        var unlit = Shader.Find("HDRP/Unlit");

        matFloor      = MakeLit("Garage Floor",      new Color(0.08f, 0.09f, 0.11f), 0.15f, 0.78f, lit);
        matWall       = MakeLit("Garage Wall",       new Color(0.11f, 0.13f, 0.16f), 0.25f, 0.42f, lit);
        matTurntable  = MakeLit("Garage Turntable",  new Color(0.05f, 0.06f, 0.075f), 0.65f, 0.88f, lit);
        matMetal      = MakeLit("Garage Steel",      new Color(0.28f, 0.31f, 0.35f), 0.88f, 0.72f, lit);
        matTireRubber = MakeLit("Garage Tire",       new Color(0.03f, 0.03f, 0.035f), 0.0f, 0.22f, lit);
        matLedWhite   = MakeUnlit("Garage LED",      new Color(2.6f, 2.8f, 3.1f), unlit);
        matLedAccent  = MakeUnlit("Garage Accent",   Palette.Accent * 2.2f, unlit);

        // Floor Deck & Cantilever Platform
        BuildPart(bayRoot.transform, "Deck", PrimitiveType.Cube, new Vector3(0f, -0.25f, 0f), new Vector3(16f, 0.5f, 16f), matFloor, true);

        // Circular Turntable Platform + Glowing Seafoam Rim
        BuildPart(bayRoot.transform, "TurntableDisk", PrimitiveType.Cylinder, new Vector3(0f, 0.02f, 0f), new Vector3(6.8f, 0.04f, 6.8f), matTurntable, true);
        turntableRing = BuildPart(bayRoot.transform, "TurntableGlowRim", PrimitiveType.Cylinder, new Vector3(0f, 0.012f, 0f), new Vector3(7.05f, 0.025f, 7.05f), matLedAccent, false);

        CarAnchor = new GameObject("TurntableCarAnchor").transform;
        CarAnchor.SetParent(bayRoot.transform, false);
        CarAnchor.localPosition = new Vector3(0f, 0.065f, 0f);
        CarAnchor.localRotation = Quaternion.Euler(0f, 18f, 0f);

        DriverPodiumAnchor = new GameObject("DriverPodiumAnchor").transform;
        DriverPodiumAnchor.SetParent(bayRoot.transform, false);
        DriverPodiumAnchor.localPosition = new Vector3(0f, 0.06f, 0f);

        // Architectural Back Wall & Side Structural Pillars
        BuildPart(bayRoot.transform, "BackWall", PrimitiveType.Cube, new Vector3(0f, 2.3f, -6.2f), new Vector3(15.6f, 4.6f, 0.35f), matWall, false);
        BuildPart(bayRoot.transform, "BackAccentBar", PrimitiveType.Cube, new Vector3(0f, 3.65f, -5.98f), new Vector3(12.2f, 0.12f, 0.08f), matLedAccent, false);

        // Garage Tool Wall Cabinets & Tire Rack
        BuildPart(bayRoot.transform, "ToolCabinetL", PrimitiveType.Cube, new Vector3(-4.2f, 1.0f, -5.5f), new Vector3(2.8f, 2.0f, 0.85f), matMetal, false);
        BuildPart(bayRoot.transform, "ToolCabinetR", PrimitiveType.Cube, new Vector3( 4.2f, 1.0f, -5.5f), new Vector3(2.8f, 2.0f, 0.85f), matMetal, false);
        BuildPart(bayRoot.transform, "TireRackFrame", PrimitiveType.Cube, new Vector3(-5.8f, 1.5f, -2.5f), new Vector3(0.65f, 2.8f, 3.4f), matMetal, false);
        for (int t = 0; t < 4; t++)
            BuildPart(bayRoot.transform, "SpareTire_" + t, PrimitiveType.Cylinder, new Vector3(-5.78f, 1.85f, -3.5f + t * 0.65f), new Vector3(0.74f, 0.24f, 0.74f), matTireRubber, false, Quaternion.Euler(0f, 0f, 90f));

        // Overhead Studio Canopy & Illuminated LED Light Bars
        BuildPart(bayRoot.transform, "CeilingRoof", PrimitiveType.Cube, new Vector3(0f, 4.6f, -0.5f), new Vector3(15.6f, 0.25f, 12.0f), matWall, false);
        for (int p = -1; p <= 1; p += 2) {
            BuildPart(bayRoot.transform, "CornerPillarF_" + p, PrimitiveType.Cube, new Vector3(p * 7.2f, 2.3f,  5.0f), new Vector3(0.35f, 4.6f, 0.35f), matMetal, false);
            BuildPart(bayRoot.transform, "CornerPillarR_" + p, PrimitiveType.Cube, new Vector3(p * 7.2f, 2.3f, -6.0f), new Vector3(0.35f, 4.6f, 0.35f), matMetal, false);
        }
        for (int b = -2; b <= 2; b++) {
            BuildPart(bayRoot.transform, "CeilingLed_" + b, PrimitiveType.Cube, new Vector3(b * 2.1f, 4.44f, 0.0f), new Vector3(0.18f, 0.06f, 8.6f), matLedWhite, false);
        }

        // Studio Key & Fill Lights
        AddGarageLight("StudioKeyLight", new Vector3(2.4f, 3.85f, 3.2f), new Color(1.0f, 0.98f, 0.95f), 44000f, 22f);
        AddGarageLight("StudioRimLight", new Vector3(-3.2f, 3.4f, -3.4f), new Color(0.55f, 0.88f, 1.0f), 34000f, 22f);

        BuildDriverFigure();
        bayRoot.SetActive(false);
    }

    void BuildDriverFigure() {
        var lit = Shader.Find("HDRP/Lit");
        matSuit          = MakeLit("Driver Suit Main",   Palette.Accent, 0.12f, 0.42f, lit);
        matSuitSecondary = MakeLit("Driver Suit Trim",   new Color(0.12f, 0.13f, 0.16f), 0.15f, 0.50f, lit);
        matHelmet        = MakeLit("Driver Helmet",      Color.white, 0.50f, 0.92f, lit);
        matVisor         = MakeLit("Driver Visor",       Palette.Gold, 0.90f, 0.97f, lit);
        matGloves        = MakeLit("Driver BootsGloves", new Color(0.08f, 0.09f, 0.11f), 0.10f, 0.35f, lit);
        matHair          = MakeLit("Driver Ponytail",    new Color(0.09f, 0.06f, 0.05f), 0.05f, 0.45f, lit);

        driverRoot = new GameObject("GarageDriverCharacter");
        driverRoot.transform.SetParent(bayRoot.transform, false);

        // Sculpted Athletic Stance (~1.78m height): Boots -> Shins -> Knee Pads -> Thighs -> Belt -> Racing Jacket -> Gloves -> Full-Face Helmet!
        // Boots & Soles
        BuildPart(driverRoot.transform, "BootL", PrimitiveType.Cube, new Vector3(-0.14f, 0.055f, 0.05f), new Vector3(0.11f, 0.11f, 0.25f), matGloves, false, Quaternion.Euler(0f, -8f, 0f));
        BuildPart(driverRoot.transform, "BootR", PrimitiveType.Cube, new Vector3( 0.14f, 0.055f, 0.02f), new Vector3(0.11f, 0.11f, 0.25f), matGloves, false, Quaternion.Euler(0f,  8f, 0f));
        BuildPart(driverRoot.transform, "BootCuffL", PrimitiveType.Cylinder, new Vector3(-0.14f, 0.14f, 0.01f), new Vector3(0.115f, 0.07f, 0.115f), matSuitSecondary, false);
        BuildPart(driverRoot.transform, "BootCuffR", PrimitiveType.Cylinder, new Vector3( 0.14f, 0.14f, -0.02f), new Vector3(0.115f, 0.07f, 0.115f), matSuitSecondary, false);

        // Legs (Lower & Upper Pants + Racing Knee Armor)
        BuildPart(driverRoot.transform, "ShinL", PrimitiveType.Capsule, new Vector3(-0.135f, 0.34f, 0.01f), new Vector3(0.14f, 0.22f, 0.14f), matSuit, false, Quaternion.Euler(3f, 0f, -2f));
        BuildPart(driverRoot.transform, "ShinR", PrimitiveType.Capsule, new Vector3( 0.135f, 0.34f, -0.01f), new Vector3(0.14f, 0.22f, 0.14f), matSuit, false, Quaternion.Euler(-2f, 0f, 2f));
        BuildPart(driverRoot.transform, "KneePadL", PrimitiveType.Sphere, new Vector3(-0.135f, 0.52f, 0.05f), new Vector3(0.13f, 0.11f, 0.10f), matSuitSecondary, false);
        BuildPart(driverRoot.transform, "KneePadR", PrimitiveType.Sphere, new Vector3( 0.135f, 0.52f, 0.03f), new Vector3(0.13f, 0.11f, 0.10f), matSuitSecondary, false);
        BuildPart(driverRoot.transform, "ThighL", PrimitiveType.Capsule, new Vector3(-0.12f, 0.72f, 0.00f), new Vector3(0.165f, 0.23f, 0.165f), matSuit, false);
        BuildPart(driverRoot.transform, "ThighR", PrimitiveType.Capsule, new Vector3( 0.12f, 0.72f, 0.00f), new Vector3(0.165f, 0.23f, 0.165f), matSuit, false);

        // Pelvis & Racing Suit Belt Harness
        BuildPart(driverRoot.transform, "Pelvis", PrimitiveType.Cylinder, new Vector3(0f, 0.91f, 0f), new Vector3(0.35f, 0.09f, 0.23f), matSuit, false);
        BuildPart(driverRoot.transform, "Belt", PrimitiveType.Cube, new Vector3(0f, 0.94f, 0f), new Vector3(0.37f, 0.055f, 0.25f), matGloves, false);
        BuildPart(driverRoot.transform, "BeltBuckle", PrimitiveType.Cube, new Vector3(0f, 0.94f, 0.128f), new Vector3(0.08f, 0.06f, 0.02f), matMetal, false);

        // Sculpted Athletic Racing Jacket Torso + Shoulders + Chest Stripes
        BuildPart(driverRoot.transform, "LowerTorso", PrimitiveType.Cylinder, new Vector3(0f, 1.09f, 0f), new Vector3(0.36f, 0.16f, 0.23f), matSuit, false);
        BuildPart(driverRoot.transform, "UpperChest", PrimitiveType.Cylinder, new Vector3(0f, 1.29f, 0f), new Vector3(0.42f, 0.15f, 0.25f), matSuit, false);
        BuildPart(driverRoot.transform, "Collar", PrimitiveType.Cylinder, new Vector3(0f, 1.44f, 0f), new Vector3(0.18f, 0.06f, 0.18f), matSuitSecondary, false);
        BuildPart(driverRoot.transform, "ZipperLine", PrimitiveType.Cube, new Vector3(0f, 1.20f, 0.126f), new Vector3(0.025f, 0.44f, 0.015f), matSuitSecondary, false);
        chestStripeObj = BuildPart(driverRoot.transform, "ChestStripes", PrimitiveType.Cube, new Vector3(0.085f, 1.24f, 0.122f), new Vector3(0.045f, 0.36f, 0.02f), matVisor, false);

        // Character-unique collar accessories
        hansCollarObj = BuildPart(driverRoot.transform, "HansCollar", PrimitiveType.Cube, new Vector3(0f, 1.41f, -0.02f), new Vector3(0.36f, 0.08f, 0.26f), matUpCarbon ? matUpCarbon : matGloves, false, Quaternion.Euler(8f, 0f, 0f));
        scarfObj = BuildPart(driverRoot.transform, "DriftScarf", PrimitiveType.Cylinder, new Vector3(0f, 1.42f, 0.02f), new Vector3(0.24f, 0.055f, 0.24f), matVisor, false);

        // Shoulder Pads + Relaxed Confident Arms + Racing Gloves
        BuildPart(driverRoot.transform, "ShoulderL", PrimitiveType.Sphere, new Vector3(-0.24f, 1.37f, 0f), new Vector3(0.16f, 0.15f, 0.16f), matSuitSecondary, false);
        BuildPart(driverRoot.transform, "ShoulderR", PrimitiveType.Sphere, new Vector3( 0.24f, 1.37f, 0f), new Vector3(0.16f, 0.15f, 0.16f), matSuitSecondary, false);
        BuildPart(driverRoot.transform, "UpperArmL", PrimitiveType.Capsule, new Vector3(-0.27f, 1.21f, 0.01f), new Vector3(0.125f, 0.17f, 0.125f), matSuit, false, Quaternion.Euler(4f, 0f, -12f));
        BuildPart(driverRoot.transform, "ForeArmL", PrimitiveType.Capsule, new Vector3(-0.29f, 1.01f, 0.08f), new Vector3(0.105f, 0.15f, 0.105f), matSuit, false, Quaternion.Euler(28f, 0f, 12f));
        BuildPart(driverRoot.transform, "GloveL", PrimitiveType.Sphere, new Vector3(-0.25f, 0.89f, 0.14f), new Vector3(0.10f, 0.12f, 0.10f), matGloves, false);

        BuildPart(driverRoot.transform, "UpperArmR", PrimitiveType.Capsule, new Vector3( 0.27f, 1.21f, 0.00f), new Vector3(0.125f, 0.17f, 0.125f), matSuit, false, Quaternion.Euler(-4f, 0f, 10f));
        BuildPart(driverRoot.transform, "ForeArmR", PrimitiveType.Capsule, new Vector3( 0.30f, 1.00f, 0.05f), new Vector3(0.105f, 0.15f, 0.105f), matSuit, false, Quaternion.Euler(14f, 0f, -4f));
        BuildPart(driverRoot.transform, "GloveR", PrimitiveType.Sphere, new Vector3( 0.31f, 0.85f, 0.08f), new Vector3(0.10f, 0.12f, 0.10f), matGloves, false);

        // Sculpted Full-Face GT / F1 Racing Helmet + Chin Bar + Curved Visor + Aero Wing
        BuildPart(driverRoot.transform, "HelmetShell", PrimitiveType.Sphere, new Vector3(0f, 1.61f, 0.00f), new Vector3(0.28f, 0.30f, 0.32f), matHelmet, false);
        BuildPart(driverRoot.transform, "HelmetChin", PrimitiveType.Cube, new Vector3(0f, 1.54f, 0.11f), new Vector3(0.21f, 0.10f, 0.14f), matHelmet, false, Quaternion.Euler(10f, 0f, 0f));
        BuildPart(driverRoot.transform, "VisorShield", PrimitiveType.Cylinder, new Vector3(0f, 1.61f, 0.05f), new Vector3(0.275f, 0.065f, 0.27f), matVisor, false);
        BuildPart(driverRoot.transform, "HelmetVentTop", PrimitiveType.Cube, new Vector3(0f, 1.755f, 0.01f), new Vector3(0.11f, 0.03f, 0.16f), matSuitSecondary, false);
        helmetWingObj = BuildPart(driverRoot.transform, "HelmetAeroWing", PrimitiveType.Cube, new Vector3(0f, 1.69f, -0.165f), new Vector3(0.24f, 0.035f, 0.09f), matSuitSecondary, false, Quaternion.Euler(-16f, 0f, 0f));
        ponytailObj = BuildPart(driverRoot.transform, "Ponytail", PrimitiveType.Capsule, new Vector3(0f, 1.50f, -0.21f), new Vector3(0.085f, 0.19f, 0.085f), matHair, false, Quaternion.Euler(34f, 0f, 0f));
    }

    public void UpdateDriverLook(DriverCatalog.Spec driver, int driverIdx = 0) {
        EnsureBuilt();
        if (matSuit) matSuit.SetColor("_BaseColor", driver.SuitColor);
        if (matSuitSecondary) matSuitSecondary.SetColor("_BaseColor", Color.Lerp(driver.SuitColor, Color.black, 0.55f));
        if (matHelmet) matHelmet.SetColor("_BaseColor", driver.HelmetColor);
        if (matVisor) matVisor.SetColor("_BaseColor", driver.VisorColor);

        // Distinct 3D silhouette & accessories per driver!
        if (driverRoot) {
            float shoulderScale = driverIdx == 3 ? 0.88f : (driverIdx == 1 ? 1.07f : 1.0f);
            driverRoot.transform.localScale = new Vector3(shoulderScale, driverIdx == 3 ? 0.96f : 1.0f, shoulderScale);
        }
        if (scarfObj) scarfObj.SetActive(driverIdx == 0);
        if (hansCollarObj) hansCollarObj.SetActive(driverIdx == 1 || driverIdx == 2);
        if (helmetWingObj) helmetWingObj.SetActive(driverIdx == 1 || driverIdx == 3);
        if (chestStripeObj) chestStripeObj.SetActive(driverIdx == 2 || driverIdx == 0);
        if (ponytailObj) ponytailObj.SetActive(driverIdx == 3);
    }

    public void SetMode(bool bayActive, bool driverFocus, CarController playerCar) {
        EnsureBuilt();
        bayRoot.SetActive(bayActive);
        if (playerCar && playerCar.body) {
            playerCar.body.isKinematic = bayActive;
            if (bayActive) {
                Vector3 carPos = driverFocus
                    ? CarAnchor.position + new Vector3(-2.3f, 0.45f, -2.5f)
                    : CarAnchor.position + Vector3.up * 0.45f;
                Quaternion carRot = driverFocus
                    ? Quaternion.Euler(0f, 38f, 0f)
                    : CarAnchor.rotation;
                playerCar.Place(carPos, carRot);
            }
        }
        if (driverRoot) {
            driverRoot.transform.localPosition = driverFocus
                ? new Vector3(0.0f, 0.06f, 0.0f)
                : new Vector3(1.95f, 0.06f, 1.65f);
            // Driver model front (+Z) faces the showcase camera (which looks from +Z toward -Z at yaw~165).
            driverRoot.transform.localRotation = driverFocus
                ? Quaternion.Euler(0f, -12f, 0f)
                : Quaternion.Euler(0f, -138f, 0f);
        }
    }

    public void SetVisible(bool show, CarController playerCar) => SetMode(show, false, playerCar);

    void Update() {
        if (!bayRoot || !bayRoot.activeSelf) return;
        if (turntableRing) turntableRing.transform.Rotate(0f, Time.unscaledDeltaTime * 10f, 0f);
    }

    /// <summary>
    /// Attaches visible stage-specific tuning parts ("đồ độ") onto the active car body.
    /// </summary>
    public void ApplyUpgradeVisuals(CarController car) {
        if (!car) return;
        var customBody = car.transform.Find("CustomCarBody");
        if (!customBody) return;
        var prev = customBody.Find("UpgradeParts");
        if (prev) Destroy(prev.gameObject);
        if (car.upgrade <= 0) return;

        var lit = Shader.Find("HDRP/Lit");
        if (!matUpCarbon) matUpCarbon = MakeLit("Upgrade Carbon", new Color(0.032f, 0.036f, 0.042f), 0.28f, 0.78f, lit);
        if (!matUpAccent) matUpAccent = MakeLit("Upgrade Accent", Palette.Gold, 0.6f, 0.85f, lit);
        var spec = CarCatalog.Get(car.modelIndex);
        matUpAccent.SetColor("_BaseColor", spec.AccentTrim);

        var root = new GameObject("UpgradeParts").transform;
        root.SetParent(customBody, false);

        BuildPart(root, "UpSplitterExt", PrimitiveType.Cube, new Vector3(0f, 0.092f, 2.28f), new Vector3(2.08f, 0.032f, 0.24f), matUpCarbon, false);
        for (int s = -1; s <= 1; s += 2) {
            BuildPart(root, "UpSideWinglet_" + s, PrimitiveType.Cube, new Vector3(s * 1.07f, 0.16f, -0.78f), new Vector3(0.04f, 0.13f, 0.34f), matUpCarbon, false);
            BuildPart(root, "UpSplitterTip_" + s, PrimitiveType.Cube, new Vector3(s * 1.02f, 0.14f, 2.28f), new Vector3(0.04f, 0.09f, 0.24f), matUpAccent, false);
        }

        if (car.upgrade >= 2) {
            for (int s = -1; s <= 1; s += 2) {
                BuildPart(root, "UpDiveCanardTop_" + s, PrimitiveType.Cube, new Vector3(s * 0.96f, 0.35f, 2.02f), new Vector3(0.20f, 0.025f, 0.26f), matUpCarbon, false, Quaternion.Euler(10f, 0f, s * -14f));
                BuildPart(root, "UpRearBlade_" + s, PrimitiveType.Cube, new Vector3(s * 0.96f, 0.42f, -2.14f), new Vector3(0.04f, 0.32f, 0.20f), matUpAccent, false);
            }
            BuildPart(root, "UpTowHook", PrimitiveType.Cube, new Vector3(-0.34f, 0.16f, 2.38f), new Vector3(0.09f, 0.02f, 0.14f), matUpAccent, false);
        }
    }

    static GameObject BuildPart(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider, Quaternion rot = default) {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        if (!keepCollider && go.TryGetComponent<Collider>(out var col)) Destroy(col);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = rot == default ? Quaternion.identity : rot;
        go.transform.localScale = scale;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.On;
        r.receiveShadows = true;
        return go;
    }

    void AddGarageLight(string name, Vector3 localPos, Color color, float intensity, float range) {
        var go = new GameObject(name);
        go.transform.SetParent(bayRoot.transform, false);
        go.transform.localPosition = localPos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        l.shadows = LightShadows.None;
    }

    static Material MakeLit(string name, Color color, float metallic, float smoothness, Shader lit) {
        var m = new Material(lit) { name = name };
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smoothness);
        HDMaterial.ValidateMaterial(m);
        return m;
    }

    static Material MakeUnlit(string name, Color color, Shader unlit) {
        var m = new Material(unlit) { name = name };
        m.SetColor("_UnlitColor", color);
        HDMaterial.ValidateMaterial(m);
        return m;
    }

    void OnDestroy() {
        DestroyMat(matFloor); DestroyMat(matWall); DestroyMat(matTurntable);
        DestroyMat(matLedWhite); DestroyMat(matLedAccent); DestroyMat(matMetal);
        DestroyMat(matTireRubber); DestroyMat(matSuit); DestroyMat(matSuitSecondary);
        DestroyMat(matHelmet); DestroyMat(matVisor); DestroyMat(matGloves);
        DestroyMat(matHair); DestroyMat(matUpCarbon); DestroyMat(matUpAccent);
        if (bayRoot) Destroy(bayRoot);
    }

    static void DestroyMat(Material m) { if (m) Destroy(m); }
}
}
