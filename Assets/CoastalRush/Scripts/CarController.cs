using UnityEngine;
using UnityEngine.InputSystem;

namespace CoastalRush {
public class CarController : MonoBehaviour {
    public WheelCollider[] wheels;
    public Transform[] rims;
    public Renderer paint;
    public Material bodyPaint;
    public bool player;
    public int nextNode;
    public float aiSpeed = 42f;
    public int modelIndex;
    public int suspensionMode; // 0 = TRACK, 1 = SPORT, 2 = DRIFT
    public int driverIndex;

    [Header("Performance")]
    public float topSpeedKmh = 310f;
    public float driveTorque = 4800f;

    [Header("Grip and drift")]
    public float driftEntrySpeedKmh = 28f;
    [Range(.6f, 2.5f)] public float driftGripStiffness = 1.0f;
    public float driftTransitionSpeed = 5.5f;

    public RaceDirector race;
    public Transform cameraTarget;
    public Rigidbody body { get; private set; }

    public float Speed => body == null ? 0f : Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up).magnitude * 3.6f;
    public float SignedSpeed => body == null ? 0f : Vector3.Dot(body.linearVelocity, transform.forward);
    public float Throttle { get; private set; }
    public float Steering => steering;
    public bool Handbrake { get; private set; }
    public float DriftAmount => driftBlend;
    public float SlipAngleDegrees { get; private set; }
    public bool IsDrifting => driftBlend > 0.16f && Speed > 25f;
    public float BrakeAmount => brake;
    public int CurrentGear { get; private set; } = 1;
    public float RpmNormalized { get; private set; }
    public float RearWheelSpin { get; private set; }
    public bool DrsActive { get; private set; }
    public bool HasCustomModel => customModelInstance != null;
    public float CurrentRpm => Mathf.Lerp(1100f, CarCatalog.Get(modelIndex).MaxRpm, RpmNormalized);

    float steering, steerCommand, brake, brakeInput, stuck, reverseHoldTime;
    float driftBlend, driftHoldTimer, handbrakePressure;
    float visualSteerAngle, activeWingAngle, activeWingLift;
    float guardContactTime = -100f, guardStuckTime;
    float roadContactTime = -100f, approachLiftSpeed;
    Vector3 roadContactNormal = Vector3.up;
    int nearestTrackIdx;
    bool reversing;
    Transform activeWingTransform;
    Vector3 activeWingRestPos;
    GameObject customModelInstance;
    Material customPaintMaterial, customBrakeMaterial, cachedRailMetal;
    AudioClip customEngineClip;

    readonly float[] wheelRollDeg = new float[4];
    readonly WheelHit[] wheelHits = new WheelHit[4];
    readonly bool[] wheelGrounded = new bool[4];
    readonly Transform[] brakeCalipers = new Transform[4];
    readonly Vector3[] caliperOffsets = new Vector3[4];
    readonly Quaternion[] caliperRotations = new Quaternion[4];
    Collider asphalt;

    AudioSource engine;
    float currentPitch = 0.75f;
    public int upgrade;
    public int tireUpgrade, brakeUpgrade;
    public float TunedPower => CarCatalog.Get(modelIndex).Horsepower + CarCatalog.GetUpgrade(modelIndex, upgrade).HpBonus;
    public float TunedTopSpeed => CarCatalog.Get(modelIndex).TopSpeedKmh + CarCatalog.GetUpgrade(modelIndex, upgrade).TopSpeedBonusKmh + DriverCatalog.Get(driverIndex).TopSpeedBonusKmh;

    static readonly float[] GearTopKmh = { 0f, 60f, 110f, 162f, 214f, 266f, 345f };

    public void SetPaint(Color color) {
        if (bodyPaint) bodyPaint.SetColor("_BaseColor", color);
        else if (paint) paint.material.SetColor("_BaseColor", color);
    }

    void Awake() {
        body = GetComponent<Rigidbody>();
        body.centerOfMass = new Vector3(0f, -0.08f, 0.10f);
        body.angularDamping = 0.2f;
        body.linearDamping = 0.015f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (player && Time.fixedDeltaTime > 0.011f)
            Time.fixedDeltaTime = 0.01f;

        var road = GameObject.Find("Coastal asphalt");
        if (road) asphalt = road.GetComponent<Collider>();

        InitializeWheelVisuals();
        ConfigureTires();

        if (!GetComponent<VehicleImpactEffects>()) gameObject.AddComponent<VehicleImpactEffects>();
        if (!GetComponent<VehicleAppearance>()) gameObject.AddComponent<VehicleAppearance>();
        if (!GetComponent<TireEffects>()) {
            var playerCar = race && race.cars != null && race.cars.Length > 0 ? race.cars[0] : null;
            var playerFx = playerCar ? playerCar.GetComponent<TireEffects>() : null;
            if (playerFx) {
                var fx = gameObject.AddComponent<TireEffects>();
                fx.smokeMaterial = playerFx.smokeMaterial;
                fx.skidMaterial = playerFx.skidMaterial;
            }
        }

        if (player) {
            InstallGuardrails();
            engine = gameObject.AddComponent<AudioSource>();
            engine.clip = CreateEngineClip(CarCatalog.Get(modelIndex));
            engine.loop = true;
            engine.volume = 0.12f;
            engine.Play();
        }
    }

    public void ApplyCarModel(int idx, GameObject prefab) {
        modelIndex = Mathf.Clamp(idx, 0, CarCatalog.Specs.Length - 1);
        var spec = CarCatalog.Get(modelIndex);
        topSpeedKmh = spec.TopSpeedKmh;
        driveTorque = spec.DriveTorque;

        if (customModelInstance) {
            customModelInstance.SetActive(false);
            Destroy(customModelInstance);
        }
        if (customPaintMaterial) Destroy(customPaintMaterial);
        if (customBrakeMaterial) Destroy(customBrakeMaterial);
        activeWingTransform = null;

        var legacyShell = transform.Find("Detailed concept car");
        if (prefab) {
            if (legacyShell) {
                foreach (var r in legacyShell.GetComponentsInChildren<Renderer>(true))
                    r.enabled = false;
            }
            customModelInstance = Instantiate(prefab, transform, false);
            customModelInstance.name = "CustomCarBody";

            var bodyTrans = customModelInstance.transform.Find("BodyPaint");
            if (bodyTrans && bodyTrans.TryGetComponent<Renderer>(out var bodyRend) && bodyRend.sharedMaterial) {
                var paintMat = new Material(bodyRend.sharedMaterial) { name = spec.AssetPrefix + " Paint (Runtime)" };
                VehicleAppearance.ConfigurePaint(paintMat);
                customPaintMaterial = paintMat;
                bodyRend.sharedMaterial = paintMat;
                bodyPaint = paintMat;
                paint = bodyRend;
            }

            Material customBrakeMat = null;
            var brakeTrans = customModelInstance.transform.Find("Brakelights");
            if (brakeTrans && brakeTrans.TryGetComponent<Renderer>(out var brakeRend) && brakeRend.sharedMaterial) {
                customBrakeMat = new Material(brakeRend.sharedMaterial) { name = spec.AssetPrefix + " Brake (Runtime)" };
                customBrakeMaterial = customBrakeMat;
                brakeRend.sharedMaterial = customBrakeMat;
            }

            activeWingTransform = customModelInstance.transform.Find("ActiveAeroWing");
            if (activeWingTransform) activeWingRestPos = activeWingTransform.localPosition;

            if (TryGetComponent<VehicleAppearance>(out var appearance))
                appearance.BindCustomAppearance(customBrakeMat, spec.CaliperColor);
        }

        if (player && engine) {
            if (customEngineClip) Destroy(customEngineClip);
            customEngineClip = CreateEngineClip(spec);
            engine.clip = customEngineClip;
            engine.Play();
        }
    }

    void OnDestroy() {
        if (customPaintMaterial) Destroy(customPaintMaterial);
        if (customBrakeMaterial) Destroy(customBrakeMaterial);
        if (customEngineClip) Destroy(customEngineClip);
    }

    public void SetSuspensionMode(int mode) {
        suspensionMode = Mathf.Clamp(mode, 0, 2);
        foreach (var wheel in wheels) {
            if (!wheel) continue;
            var spring = wheel.suspensionSpring;
            spring.spring = suspensionMode == 0 ? 44000f : suspensionMode == 1 ? 39000f : 42000f;
            spring.damper = suspensionMode == 0 ? 5600f : suspensionMode == 1 ? 5100f : 4900f;
            wheel.suspensionSpring = spring;
        }
    }

    void OnEnable() {
        body = GetComponent<Rigidbody>();
    }

    static AudioClip CreateEngineClip(CarCatalog.Spec spec) {
        const int sampleRate = 22050;
        const int length = 22050;
        float f0 = spec.BasePitchHz > 10f ? Mathf.Round(spec.BasePitchHz) : 55f;
        float[] samples = new float[length];
        for (int i = 0; i < length; i++) {
            float t = (float)i / sampleRate;
            float s;
            if (spec.CylinderOrder == 12) {
                // High-screaming F1 Cosworth V12 harmonic blend.
                s = 0.28f * Mathf.Sin(t * Mathf.PI * 2f * f0)
                  + 0.24f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 2f))
                  + 0.20f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 3f))
                  + 0.14f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 4f))
                  + 0.08f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 6f));
            } else if (spec.CylinderOrder == 6) {
                // Distinct crisp Porsche Flat-6 boxer bark.
                s = 0.34f * Mathf.Sin(t * Mathf.PI * 2f * f0)
                  + 0.20f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 1.5f))
                  + 0.22f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 3f))
                  + 0.10f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 4.5f));
            } else {
                // Muscular twin-turbo / flat-plane V8 growl.
                s = 0.36f * Mathf.Sin(t * Mathf.PI * 2f * f0)
                  + 0.26f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 2f))
                  + 0.15f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 3f))
                  + 0.09f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 4f))
                  + 0.05f * Mathf.Sin(t * Mathf.PI * 2f * (f0 * 6f));
            }
            samples[i] = Mathf.Clamp(s, -0.95f, 0.95f);
        }
        var clip = AudioClip.Create(spec.AssetPrefix + " Engine", length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    void Update() {
        if (!race) return;
        bool drive = race.CanDrive;
        float speed = Speed;
        UpdateGearbox(speed);

        if (player) {
            var k = Keyboard.current;
            var pad = Gamepad.current;

            float forward = drive && k != null && (k.wKey.isPressed || k.upArrowKey.isPressed) ? 1f : 0f;
            float back = drive && k != null && (k.sKey.isPressed || k.downArrowKey.isPressed) ? 1f : 0f;
            float rawSteer = drive && k != null
                ? ((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) -
                   (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f))
                : 0f;

            if (drive && pad != null) {
                forward = Mathf.Max(forward, pad.rightTrigger.ReadValue());
                back = Mathf.Max(back, pad.leftTrigger.ReadValue());
                rawSteer += pad.leftStick.x.ReadValue();
            }

            if (back < 0.1f || forward > 0.1f || !drive) {
                reversing = false;
                reverseHoldTime = 0f;
            } else if (!reversing) {
                reverseHoldTime = speed < 2.8f && Mathf.Abs(SignedSpeed) < 0.9f ? reverseHoldTime + Time.deltaTime : 0f;
                if (reverseHoldTime >= 0.15f) reversing = true;
            }

            brakeInput = drive && !reversing ? back : 0f;
            float targetThrottle = !drive ? 0f : reversing ? -back : (back > 0.15f ? 0f : forward);
            float throttleRate = Mathf.Abs(targetThrottle) > Mathf.Abs(Throttle) ? 9f : 14f;
            Throttle = drive ? Mathf.MoveTowards(Throttle, targetThrottle, throttleRate * Time.deltaTime) : 0f;
            if (brakeInput > 0.15f) Throttle = 0f;

            brake = drive ? Mathf.MoveTowards(brake, brakeInput, (brakeInput > brake ? 14f : 18f) * Time.deltaTime) : 1f;

            bool kbHandbrake = k != null && k.spaceKey.isPressed;
            bool padHandbrake = pad != null && (pad.buttonSouth.isPressed || pad.buttonEast.isPressed);
            Handbrake = drive && (kbHandbrake || padHandbrake);

            steerCommand = Mathf.Clamp(rawSteer, -1f, 1f);
            bool returningOrCounter = Mathf.Abs(steerCommand) < 0.08f || steerCommand * steering < 0f;
            float steerResponse = returningOrCounter
                ? 13.5f
                : Mathf.Lerp(9.5f, 6.8f, Mathf.Clamp01(speed / 220f)) * (1f + DriverCatalog.Get(driverIndex).SteerResponseBonus);
            steering = Mathf.MoveTowards(steering, steerCommand, steerResponse * Time.deltaTime);

            if (drive && k != null && k.rKey.wasPressedThisFrame) Recover();
            if (drive && k != null && k.tKey.wasPressedThisFrame && CarCatalog.Get(modelIndex).HasDampingMode) {
                race.CycleSuspension();
            }
            if (k != null && k.cKey.wasPressedThisFrame) race.ToggleCamera();

            var spec = CarCatalog.Get(modelIndex);
            DrsActive = drive && spec.HasDrs && speed > 135f && Throttle > 0.5f && Mathf.Abs(steering) < 0.26f && !Handbrake && brake < 0.1f;

            if (activeWingTransform) {
                float targetPitch = 0f;
                float targetLift = 0f;
                if (spec.HasDrs) {
                    targetPitch = DrsActive ? -13f : (brake > 0.12f || Handbrake ? 14f : Mathf.Lerp(2f, 8f, Mathf.Clamp01(speed / 220f)));
                } else if (spec.Id == CarCatalog.CarModelId.McLarenSenna) {
                    targetPitch = brake > 0.12f || Handbrake ? 24f : Mathf.Lerp(0f, 8f, Mathf.Clamp01(speed / 240f));
                } else if (spec.Id == CarCatalog.CarModelId.McLaren750S) {
                    bool deployed = speed > 85f || brake > 0.12f;
                    targetLift = deployed ? 0.055f : 0f;
                    targetPitch = brake > 0.12f || Handbrake ? 21f : (deployed ? 7f : 0f);
                }
                activeWingAngle = Mathf.Lerp(activeWingAngle, targetPitch, 1f - Mathf.Exp(-10f * Time.deltaTime));
                activeWingLift = Mathf.Lerp(activeWingLift, targetLift, 1f - Mathf.Exp(-8f * Time.deltaTime));
                activeWingTransform.localPosition = activeWingRestPos + Vector3.up * activeWingLift;
                activeWingTransform.localRotation = Quaternion.Euler(activeWingAngle, 0f, 0f);
            }

            if (engine) {
                float rpmScale = Mathf.Lerp(0.68f, spec.MaxRpm > 9500f ? 2.25f : 1.88f, RpmNormalized);
                float targetPitch = rpmScale + driftBlend * 0.12f + Mathf.Abs(Throttle) * 0.08f;
                currentPitch = Mathf.Lerp(currentPitch, targetPitch, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
                engine.pitch = currentPitch;
                float gain = RaceDirector.EffectiveAudioGain * RaceDirector.SfxGain;
                engine.volume = gain * (drive ? Mathf.Lerp(0.085f, 0.16f, Mathf.Max(RpmNormalized * 0.6f, Mathf.Abs(Throttle))) : 0.04f);
            }
        } else {
            if (!drive || race.mode != RaceDirector.Mode.Race) {
                Throttle = 0f;
                brake = 1f;
                return;
            }
            Vector3 target = race.route[nextNode];
            target.y = transform.position.y;
            if (Vector3.Distance(transform.position, target) < 14f)
                nextNode = (nextNode + 1) % race.route.Length;

            Vector3 aimPoint = race.route[(nextNode + 3) % race.route.Length];
            Vector3 farPoint = race.route[(nextNode + 7) % race.route.Length];
            Vector3 local = transform.InverseTransformPoint(aimPoint);
            Vector3 localFar = transform.InverseTransformPoint(farPoint);
            float nearSteer = Mathf.Atan2(local.x, Mathf.Max(1f, local.z)) * Mathf.Rad2Deg / 26f;
            float farAngle = Mathf.Abs(Mathf.Atan2(localFar.x, Mathf.Max(1f, localFar.z)) * Mathf.Rad2Deg);
            steering = Mathf.Clamp(nearSteer, -1f, 1f);

            float cornerFactor = Mathf.Clamp01(farAngle / 42f);
            float effectiveSpeed = Mathf.Max(aiSpeed, 38f);
            float desired = effectiveSpeed * Mathf.Lerp(1f, 0.56f, cornerFactor);
            Throttle = SignedSpeed < desired ? 1f : 0.15f;
            brake = SignedSpeed > desired + 4.5f ? 0.45f : 0f;

            stuck = speed < 3f ? stuck + Time.deltaTime : 0f;
            if (stuck > 5f) { Recover(); stuck = 0f; }
        }

        if (transform.position.y < -10f) Recover();
    }

    void UpdateGearbox(float speedKmh) {
        if (reversing || (SignedSpeed < -2.5f && driftBlend < 0.25f)) {
            CurrentGear = 0;
            RpmNormalized = Mathf.Clamp01(0.25f + speedKmh / 65f);
            return;
        }
        int g = 1;
        while (g < 6 && speedKmh > GearTopKmh[g]) g++;
        CurrentGear = g;
        float low = g == 1 ? 0f : GearTopKmh[g - 1] * 0.78f;
        float high = GearTopKmh[g];
        float baseRpm = Mathf.InverseLerp(low, high, speedKmh);
        RpmNormalized = Mathf.Clamp01(0.22f + baseRpm * 0.76f + (RearWheelSpin * 0.14f));
    }

    void InitializeWheelVisuals() {
        if (rims == null || rims.Length != 4) return;
        string[] modelNames = { "WheelFrontL", "WheelFrontR", "WheelRearL", "WheelRearR" };
        for (int i = 0; i < 4; i++) {
            if (!rims[i]) continue;
            Transform model = rims[i].Find(modelNames[i]);
            if (!model) continue;
            if (i < 2) {
                float roll = model.localEulerAngles.x;
                model.localRotation = Quaternion.AngleAxis(roll, Vector3.right);
            }
            Transform caliper = model.Find(modelNames[i] + "BrakePad");
            if (!caliper) continue;
            brakeCalipers[i] = caliper;
            caliperOffsets[i] = rims[i].InverseTransformPoint(caliper.position);
            caliperRotations[i] = Quaternion.Inverse(rims[i].rotation) * caliper.rotation;
            caliper.SetParent(rims[i].parent, true);
        }
    }

    void LateUpdate() {
        if (wheels == null || rims == null) return;
        float dt = Time.deltaTime;
        float forwardSpeed = SignedSpeed;

        for (int i = 0; i < Mathf.Min(wheels.Length, rims.Length); i++) {
            if (!wheels[i] || !rims[i]) continue;

            if (player) {
                // Keep WheelCollider suspension height, while driving wheel roll & countersteer smoothly.
                wheels[i].GetWorldPose(out Vector3 position, out _);
                bool rear = i >= 2;
                float spinSpeed = forwardSpeed / Mathf.Max(0.2f, wheels[i].radius);
                if (rear && handbrakePressure > 0.35f) spinSpeed = 0f;
                else if (rear && Throttle > 0.2f) spinSpeed *= (1f + driftBlend * 0.65f);

                wheelRollDeg[i] = (wheelRollDeg[i] + spinSpeed * Mathf.Rad2Deg * dt) % 360f;
                float steerDeg = rear ? 0f : visualSteerAngle;
                Quaternion hubRot = wheels[i].transform.rotation * Quaternion.AngleAxis(steerDeg, Vector3.up);
                rims[i].SetPositionAndRotation(position, hubRot * Quaternion.AngleAxis(wheelRollDeg[i], Vector3.right));

                if (i < brakeCalipers.Length && brakeCalipers[i])
                    brakeCalipers[i].SetPositionAndRotation(position + hubRot * caliperOffsets[i], hubRot * caliperRotations[i]);
            } else {
                wheels[i].GetWorldPose(out Vector3 position, out Quaternion spin);
                rims[i].SetPositionAndRotation(position, spin);
                if (i >= brakeCalipers.Length || !brakeCalipers[i]) continue;
                Quaternion hub = wheels[i].transform.rotation * Quaternion.AngleAxis(wheels[i].steerAngle, Vector3.up);
                brakeCalipers[i].SetPositionAndRotation(position + hub * caliperOffsets[i], hub * caliperRotations[i]);
            }
        }
    }

    void ConfigureTires() {
        if (wheels == null || wheels.Length != 4) return;
        for (int i = 0; i < wheels.Length; i++) {
            WheelCollider wheel = wheels[i];
            wheel.ConfigureVehicleSubsteps(5f, 14, 18);

            var spring = wheel.suspensionSpring;
            spring.spring = 44000f;
            spring.damper = 5600f;
            spring.targetPosition = 0.46f;
            wheel.suspensionSpring = spring;

            if (player) {
                // Player uses unified planar grip/drift physics on the Rigidbody for zero WheelCollider chatter/snap.
                // Minimal motorTorque keeps WheelCollider grounded without fighting lateral drift.
                var forward = wheel.forwardFriction;
                forward.stiffness = 0f;
                wheel.forwardFriction = forward;

                var lateral = wheel.sidewaysFriction;
                lateral.stiffness = 0f;
                wheel.sidewaysFriction = lateral;
            } else {
                var lateral = wheel.sidewaysFriction;
                lateral.stiffness = 2.1f;
                wheel.sidewaysFriction = lateral;
            }
        }
    }

    void FixedUpdate() {
        if (!body || wheels == null || wheels.Length != 4 || body.isKinematic) return;

        float dt = Time.fixedDeltaTime;
        Vector3 velocity = body.linearVelocity;
        Vector3 planarVel = Vector3.ProjectOnPlane(velocity, Vector3.up);
        float planarSpeed = planarVel.magnitude;
        float speed = planarSpeed * 3.6f;

        int frontGrounded = 0, rearGrounded = 0;
        Vector3 groundNormal = Vector3.zero;
        int groundedCount = 0;
        for (int i = 0; i < wheels.Length; i++) {
            wheelGrounded[i] = wheels[i].GetGroundHit(out wheelHits[i]);
            if (!wheelGrounded[i]) continue;
            if (i < 2) frontGrounded++;
            else rearGrounded++;
            groundNormal += wheelHits[i].normal;
            groundedCount++;
        }
        groundNormal = groundedCount > 0 ? (groundNormal / groundedCount).normalized : Vector3.up;
        if (groundedCount >= 2 && groundNormal.y > .55f) {
            roadContactTime = Time.fixedTime;
            roadContactNormal = groundNormal;
            approachLiftSpeed = Vector3.Dot(velocity, groundNormal);
        }

        if (!player) {
            StepAI(speed);
            EnforceTrackBounds(8.85f);
            return;
        }

        // Prevent WheelCollider sleep lock while keeping suspension active.
        for (int i = 0; i < 4; i++) {
            wheels[i].motorTorque = 0.001f;
            wheels[i].brakeTorque = 0f;
        }

        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, groundNormal).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, groundNormal).normalized;
        if (forward.sqrMagnitude < 0.01f) forward = transform.forward;
        if (right.sqrMagnitude < 0.01f) right = transform.right;

        Vector3 slopeVel = Vector3.ProjectOnPlane(velocity, groundNormal);
        float forwardSpeed = Vector3.Dot(slopeVel, forward);
        float rightSpeed = Vector3.Dot(slopeVel, right);

        float slipDegrees = planarSpeed > 3f
            ? Mathf.Atan2(rightSpeed, Mathf.Max(2.5f, Mathf.Abs(forwardSpeed))) * Mathf.Rad2Deg
            : 0f;
        if (forwardSpeed < -2f && driftBlend < 0.25f) slipDegrees = 0f;
        SlipAngleDegrees = slipDegrees;
        float absoluteSlip = Mathf.Abs(slipDegrees);

        bool playerDriving = race && race.CanDrive;
        bool groundedAny = groundedCount >= 2;
        bool onAsphalt = !asphalt || !wheelGrounded[2] || wheelHits[2].collider == asphalt;
        float surfaceGrip = onAsphalt ? 1f : 0.78f;

        // Smooth continuous drift state (Handbrake, Trail-brake, or Power-turn above 52 km/h).
        float steerAbs = Mathf.Abs(steering);
        float intent = 0f;
        if (playerDriving && groundedAny && speed >= driftEntrySpeedKmh && forwardSpeed > -1.5f) {
            if (Handbrake && (steerAbs > 0.08f || absoluteSlip > 4f))
                intent = 1.0f;
            else if (brakeInput > 0.16f && steerAbs > 0.18f && speed > 36f)
                intent = 0.94f;
            else if (Throttle > 0.35f && steerAbs > 0.52f && speed > 50f)
                intent = Mathf.Lerp(0.55f, 0.92f, Mathf.InverseLerp(0.52f, 0.92f, steerAbs));
            else if (absoluteSlip > 5.5f && (Throttle > 0.15f || steerAbs > 0.10f))
                intent = Mathf.Clamp01(Mathf.InverseLerp(4f, 22f, absoluteSlip));
        }

        if (intent > 0.4f) driftHoldTimer = 0.35f;
        else driftHoldTimer = Mathf.Max(0f, driftHoldTimer - dt);

        float targetBlend = (playerDriving && groundedAny && speed >= driftEntrySpeedKmh)
            ? Mathf.Max(intent, driftHoldTimer > 0f && absoluteSlip > 4f ? 0.78f : 0f)
            : 0f;
        float blendRate = targetBlend > driftBlend ? Mathf.Max(7.5f, driftTransitionSpeed) : 3.4f;
        driftBlend = Mathf.Lerp(driftBlend, targetBlend, 1f - Mathf.Exp(-blendRate * dt));
        handbrakePressure = Mathf.MoveTowards(handbrakePressure, Handbrake ? 1f : 0f, (Handbrake ? 14f : 18f) * dt);

        // 1. Longitudinal Force: crisp acceleration, smooth speed cap, progressive braking/reverse, + CarCatalog spec feel.
        var carSpec = CarCatalog.Get(modelIndex);
        var upgSpec = CarCatalog.GetUpgrade(modelIndex, upgrade);
        var drvSpec = DriverCatalog.Get(driverIndex);
        float hpScale = Mathf.Clamp(TunedPower / (carSpec.MassKg * 0.54f), 0.90f, 1.32f);
        float drsSpeedBonus = DrsActive ? 16f : 0f;
        float speedLimit = TunedTopSpeed + drsSpeedBonus;
        float accelRatio = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(speedLimit * 0.85f, speedLimit, speed));
        float maxForwardAccel = 11.2f * hpScale * surfaceGrip;
        float driveAccel = 0f;

        if (!playerDriving) {
            // Hold stationary on start/pause.
            if (groundedAny) body.AddForce(-slopeVel * 6f, ForceMode.Acceleration);
        } else if (groundedAny) {
            if (brakeInput > 0.1f && forwardSpeed > 0.5f) {
                driveAccel = -brake * carSpec.BrakePower * (1f + brakeUpgrade * carSpec.StageBrakeGain) * surfaceGrip;
            } else if (reversing && Throttle < -0.05f) {
                float revFalloff = 1f - Mathf.InverseLerp(45f, 70f, speed);
                driveAccel = Throttle * 9.5f * revFalloff * surfaceGrip;
            } else if (Throttle > 0.01f) {
                float handbrakeDrag = 1f - handbrakePressure * 0.55f;
                float launchBoost = 1f + 0.25f * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(15f, 110f, speed)));
                driveAccel = Throttle * maxForwardAccel * accelRatio * handbrakeDrag * launchBoost;
            }

            // Drive along a subtle blend of nose forward and velocity arc during drift so speed doesn't die in corners.
            Vector3 driveDir = driftBlend > 0.1f && planarSpeed > 5f
                ? Vector3.Lerp(forward, planarVel.normalized, driftBlend * 0.25f).normalized
                : forward;
            body.AddForce(driveDir * driveAccel, ForceMode.Acceleration);

            // Natural aero + rolling drag when coasting.
            float coastDrag = Mathf.Abs(Throttle) < 0.05f && brake < 0.05f ? 1.45f : 0.22f;
            if (speed > 1f)
                body.AddForce(-planarVel.normalized * (coastDrag + 0.00018f * speed * speed), ForceMode.Acceleration);
        }

        // 2. Lateral Grip & Forza-Smooth Drift Physics (Single unified solver, zero chatter!).
        if (playerDriving && groundedAny) {
            // Aero Downforce & Steering Dial Suspension tuning + Driver perk + Model Upgrade downforce.
            float aeroRatio = Mathf.Clamp01(speed / 240f);
            float downforceGrip = 1f + (carSpec.DownforceGripBoost + upgSpec.DownforceBonus) * aeroRatio * aeroRatio;
            float suspGripMul = !carSpec.HasDampingMode ? 1f : (suspensionMode == 0 ? 1.10f : (suspensionMode == 2 ? 0.86f : 1f));
            float driverGripMul = 1f + drvSpec.CornerGripBonus;
            bool counterSteering = steerAbs > 0.12f && (steering * slipDegrees > 0f);
            float exitFactor = steerAbs < 0.10f ? 0.65f : (counterSteering ? 0.85f : 0f);
            float activeDriftGrip = Mathf.Lerp(carSpec.DriftGripStiffness * driftGripStiffness * suspGripMul * driverGripMul, 3.6f, exitFactor);
            float baseLateralGrip = Mathf.Lerp(11.5f * downforceGrip * driverGripMul, activeDriftGrip, driftBlend) * surfaceGrip
                * (1f + tireUpgrade * carSpec.StageTireGain);
            if (handbrakePressure > 0.05f)
                baseLateralGrip = Mathf.Lerp(baseLateralGrip, 0.78f * surfaceGrip, handbrakePressure);
            // Progressive safety catch above 42 deg so the car NEVER spins out 180 deg!
            float catchGrip = Mathf.InverseLerp(42f, 54f, absoluteSlip);
            float lateralGrip = Mathf.Lerp(baseLateralGrip, 8.8f, catchGrip);

            // Apply smooth lateral tire damping force perpendicular to chassis forward.
            float lateralAccel = Mathf.Clamp(-rightSpeed * lateralGrip, -36f, 36f);
            body.AddForce(right * lateralAccel, ForceMode.Acceleration);

            // 3. Smooth Yaw / Slip-Angle Steering Control.
            float speedTurnScale = Mathf.Lerp(1.0f, 0.44f, Mathf.InverseLerp(30f, 260f, speed));
            float lowSpeedFade = Mathf.InverseLerp(1.5f, 18f, speed);
            float reverseSign = forwardSpeed < -0.5f && driftBlend < 0.2f ? -1f : 1f;

            float gripYawRate = steering * 2.15f * (carSpec.DriftAgility + upgSpec.AgilityBonus) * speedTurnScale * lowSpeedFade * reverseSign;
            // In drift: smoothly regulate slip angle (steering -1 -> +40 deg) while tracking tight hairpin curvature.
            float targetSlipMax = Mathf.Lerp(40f, 30f, Mathf.InverseLerp(45f, 200f, speed));
            if (handbrakePressure > 0.15f && steerAbs > 0.1f) targetSlipMax = 44f;
            float desiredSlip = steerAbs > 0.06f ? -steering * targetSlipMax : 0f;
            float slipError = desiredSlip - slipDegrees;
            float curveFeedforward = steering * Mathf.Lerp(0.95f, 0.48f, Mathf.InverseLerp(40f, 200f, speed));
            float driftYawRate = curveFeedforward - Mathf.Clamp(slipError * 0.095f, -2.35f, 2.35f);

            float targetYawRate = Mathf.Lerp(gripYawRate, driftYawRate, driftBlend);
            float currentYawRate = Vector3.Dot(body.angularVelocity, transform.up);
            float yawResponse = Mathf.Lerp(12.5f, 8.2f, driftBlend);
            float nextYawRate = Mathf.Lerp(currentYawRate, targetYawRate, 1f - Mathf.Exp(-yawResponse * dt));

            // Preserve pitch/roll angular velocity from suspension while setting smooth yaw rate.
            Vector3 localAngVel = transform.InverseTransformDirection(body.angularVelocity);
            localAngVel.y = nextYawRate;
            body.angularVelocity = transform.TransformDirection(localAngVel);
        }

        // Visual front wheel steer: direct turn-in in grip, crisp counter-steering in drift!
        float gripWheelDeg = steering * Mathf.Lerp(32f, 14f, Mathf.InverseLerp(20f, 260f, speed));
        float driftCounterDeg = Mathf.Clamp(slipDegrees * 0.88f + steering * 14f, -40f, 40f);
        float targetVisualSteer = Mathf.Lerp(gripWheelDeg, driftCounterDeg, driftBlend);
        visualSteerAngle = Mathf.Lerp(visualSteerAngle, targetVisualSteer, 1f - Mathf.Exp(-14f * dt));
        RearWheelSpin = Mathf.Clamp01(driftBlend + (Throttle > 0.5f && speed < 40f ? 0.4f : 0f));

        // Downforce + anti-roll keeps suspension grounded and smooth over hills.
        body.AddForce(-transform.up * (velocity.sqrMagnitude * 2.1f + 450f));
        AntiRoll(0, 1, 6800f);
        AntiRoll(2, 3, 6800f);

        // Hard anti-climb guardrail containment: physically impossible to ramp/escape outside guardrails.
        if (playerDriving) EnforceTrackBounds(8.65f);

        if (playerDriving && Throttle > 0.2f && brake < 0.1f && !Handbrake && speed < 5f && Time.time - guardContactTime < 0.25f) {
            guardStuckTime += dt;
            if (guardStuckTime > 2.2f) { guardStuckTime = 0f; Recover(); }
        } else {
            guardStuckTime = 0f;
        }
    }

    void EnforceTrackBounds(float maxHalfWidth) {
        if (!race || race.route == null || race.route.Length < 4 || !body) return;
        var route = race.route;
        int n = route.Length;

        Vector3 pos = body.position;
        int bestIdx = nearestTrackIdx % n;
        float bestD2 = float.MaxValue;
        for (int offset = -18; offset <= 18; offset++) {
            int idx = (nearestTrackIdx + offset + n) % n;
            float dx = route[idx].x - pos.x, dz = route[idx].z - pos.z;
            float d2 = dx * dx + dz * dz;
            if (d2 < bestD2) { bestD2 = d2; bestIdx = idx; }
        }
        if (bestD2 > 225f) {
            for (int idx = 0; idx < n; idx++) {
                float dx = route[idx].x - pos.x, dz = route[idx].z - pos.z;
                float d2 = dx * dx + dz * dz;
                if (d2 < bestD2) { bestD2 = d2; bestIdx = idx; }
            }
        }
        nearestTrackIdx = bestIdx;

        Vector3 pPrev = route[(bestIdx - 1 + n) % n];
        Vector3 pCurr = route[bestIdx];
        Vector3 pNext = route[(bestIdx + 1) % n];
        Vector3 seg = pNext - pPrev;
        seg.y = 0f;
        if (seg.sqrMagnitude < 0.001f) return;
        Vector3 tangent = seg.normalized;
        Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;

        Vector3 offsetVec = pos - pCurr;
        float lat = Vector3.Dot(offsetVec, side);
        float absLat = Mathf.Abs(lat);
        if (absLat <= maxHalfWidth) return;

        // Keep vehicle firmly inside the track guardrails and kill upward climb impulse.
        Vector3 outward = side * Mathf.Sign(lat);
        Vector3 clampedPos = pos - outward * (absLat - maxHalfWidth);
        if (clampedPos.y > pCurr.y + 1.8f) clampedPos.y = pCurr.y + 1.0f;
        body.position = clampedPos;
        transform.position = clampedPos;

        Vector3 vel = body.linearVelocity;
        float outVel = Vector3.Dot(vel, outward);
        if (outVel > 0f) vel -= outward * (outVel + 1.5f);
        if (vel.y > 0.35f) vel.y = 0f;
        body.linearVelocity = vel;

        if (Vector3.Dot(transform.forward, outward) > 0.35f) {
            Quaternion safeRot = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(tangent, Vector3.up), 0.14f);
            body.MoveRotation(safeRot);
        }
        guardContactTime = Time.time;
    }

    void StepAI(float speed) {
        Vector3 velocity = body.linearVelocity;
        float speedLimit = 215f;
        float torqueFalloff = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(180f, speedLimit, speed));
        float aiMotor = Throttle * 4200f * torqueFalloff;
        for (int i = 0; i < wheels.Length; i++) {
            bool rear = i >= 2;
            wheels[i].steerAngle = rear ? 0f : steering * 28f;
            wheels[i].motorTorque = rear ? aiMotor * 0.7f : aiMotor * 0.3f;
            wheels[i].brakeTorque = brake * (rear ? 3600f : 5000f);
        }
        body.AddForce(-transform.up * (velocity.sqrMagnitude * 2.0f + 400f));
        AntiRoll(0, 1, 6500f);
        AntiRoll(2, 3, 6500f);
        float yawRate = Vector3.Dot(body.angularVelocity, transform.up);
        body.AddTorque(transform.up * (-yawRate * 1.2f), ForceMode.Acceleration);
    }

    void OnCollisionEnter(Collision collision) => HandleRailContact(collision);
    void OnCollisionStay(Collision collision) => HandleRailContact(collision);

    void HandleRailContact(Collision collision) {
        if (collision.collider.name != "Smooth guardrail collision" && collision.collider.name != "Coastal safety rail") return;
        guardContactTime = Time.time;
        if (Time.fixedTime - roadContactTime > .16f) return;
        // A grounded car slides along a vertical rail. Discard the upward kick from pitch/roll contact leverage.
        float lift = Vector3.Dot(body.linearVelocity, roadContactNormal);
        float allowedLift = Mathf.Clamp(approachLiftSpeed, 0f, .75f);
        if (lift > allowedLift) body.linearVelocity -= roadContactNormal * (lift - allowedLift);
        Vector3 angular = body.angularVelocity;
        body.angularVelocity = Vector3.Project(angular, roadContactNormal)
            + Vector3.ClampMagnitude(Vector3.ProjectOnPlane(angular, roadContactNormal), .65f);
    }

    public void InstallGuardrails(bool forceRebuild = false) {
        if (!race || race.route == null || race.route.Length < 2) return;
        var existing = GameObject.Find("Runtime guardrail collision");
        if (existing) {
            if (!forceRebuild) return;
            Destroy(existing);
        }
        var root = new GameObject("Runtime guardrail collision");
        var slick = new PhysicsMaterial("Guardrail low friction") {
            staticFriction = 0f,
            dynamicFriction = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum,
            bounciness = 0f
        };
        var box = GetComponent<BoxCollider>();
        if (box) box.sharedMaterial = slick;

        if (!cachedRailMetal) {
            foreach (var col in FindObjectsByType<BoxCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None)) {
                if (col.name != "Coastal safety rail") continue;
                col.enabled = false;
                if (!cachedRailMetal && col.TryGetComponent<Renderer>(out var rail)) cachedRailMetal = rail.sharedMaterial;
            }
        }
        var guardrail = root.AddComponent<GuardrailMesh>();
        guardrail.BuildCollision(race.route, slick);
        if (cachedRailMetal) {
            var terrain = GameObject.Find("Coastal land");
            guardrail.Build(race.route, cachedRailMetal, terrain ? terrain.GetComponent<Collider>() : null);
            foreach (var part in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                if (part.name == "Coastal safety rail" || part.name == "Rail post") part.enabled = false;
        }

        // Tall 8m overlapping box barriers prevent ramping over rails on sharp outer corners.
        for (int i = 0; i < race.route.Length; i++) {
            Vector3 a = race.route[i], b = race.route[(i + 1) % race.route.Length];
            Vector3 direction = b - a;
            Vector3 side = Vector3.Cross(Vector3.up, direction).normalized;
            Quaternion rot = Quaternion.LookRotation(direction.normalized, Vector3.up);
            for (int s = -1; s <= 1; s += 2) {
                var part = new GameObject("Smooth guardrail collision");
                part.transform.SetParent(root.transform, false);
                part.transform.position = (a + b) * 0.5f + side * (s * 9.85f) + Vector3.up * 3.5f;
                part.transform.rotation = rot;
                var wall = part.AddComponent<BoxCollider>();
                wall.size = new Vector3(0.75f, 8.0f, direction.magnitude + 1.6f);
                wall.sharedMaterial = slick;
            }
        }
    }

    void AntiRoll(int a, int b, float stiffness) {
        bool ga = wheelGrounded[a], gb = wheelGrounded[b];
        WheelHit ha = wheelHits[a], hb = wheelHits[b];
        float ta = ga ? (-wheels[a].transform.InverseTransformPoint(ha.point).y - wheels[a].radius) / wheels[a].suspensionDistance : 1f;
        float tb = gb ? (-wheels[b].transform.InverseTransformPoint(hb.point).y - wheels[b].radius) / wheels[b].suspensionDistance : 1f;
        float force = (ta - tb) * stiffness;
        if (ga) body.AddForceAtPosition(wheels[a].transform.up * -force, wheels[a].transform.position);
        if (gb) body.AddForceAtPosition(wheels[b].transform.up * force, wheels[b].transform.position);
    }

    public void Place(Vector3 p, Quaternion q) {
        transform.SetPositionAndRotation(p, q);
        if (body) {
            body.position = p;
            body.rotation = q;
            if (!body.isKinematic) {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
        }
        driftBlend = 0f; driftHoldTimer = 0f;
        handbrakePressure = 0f; SlipAngleDegrees = 0f; RearWheelSpin = 0f; visualSteerAngle = 0f;
        Handbrake = false; steering = 0f; steerCommand = 0f;
        Throttle = 0f; brake = 0f; brakeInput = 0f;
        guardContactTime = -100f; guardStuckTime = 0f;
        roadContactTime = -100f; approachLiftSpeed = 0f; roadContactNormal = Vector3.up;
        reversing = false; reverseHoldTime = 0f;
    }

    public void Recover() {
        int index = player ? 0 : (nextNode - 2 + race.route.Length) % race.route.Length;
        if (player) {
            float best = float.MaxValue;
            for (int i = 0; i < race.route.Length; i++) {
                var d = race.route[i] - transform.position;
                d.y = 0f;
                float s = d.sqrMagnitude;
                if (s < best) { best = s; index = i; }
            }
        }
        var p = race.route[index];
        var q = Quaternion.LookRotation(race.route[(index + 1) % race.route.Length] - p);
        Place(p + Vector3.up * 0.7f, q);
    }
}
}
