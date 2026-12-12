using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CoastalRush
{
    // Crisp double-sided tire skid marks and synthesized tire squeal audio (smoke removed per user request).
    [RequireComponent(typeof(CarController))]
    public sealed class TireEffects : MonoBehaviour
    {
        public Material smokeMaterial;
        public Material skidMaterial;
        CarController car;
        Material runtimeSkidMat;
        readonly TrailRenderer[] marks = new TrailRenderer[2];
        readonly Vector3[] previousContact = new Vector3[2];
        readonly bool[] emittingFromContact = new bool[2];
        AudioSource screechAudio;
        AudioClip screechClip;

        void Awake()
        {
            car = GetComponent<CarController>();
            var unlit = Shader.Find("HDRP/Unlit");
            if (unlit)
            {
                runtimeSkidMat = new Material(unlit) { name = "Runtime Tire Skid" };
                runtimeSkidMat.SetColor("_UnlitColor", Palette.TireSkidColor);
                runtimeSkidMat.SetFloat("_SurfaceType", 1f);
                runtimeSkidMat.SetFloat("_BlendMode", 0f);
                runtimeSkidMat.SetFloat("_DoubleSidedEnable", 1f);
                runtimeSkidMat.SetFloat("_ZWrite", 0f);
                runtimeSkidMat.renderQueue = 2960;
                HDMaterial.ValidateMaterial(runtimeSkidMat);
            }

            for (int i = 0; i < 2; i++)
            {
                var trailObject = new GameObject("Rear tire skid " + i);
                trailObject.transform.SetParent(transform, false);
                var trail = trailObject.AddComponent<TrailRenderer>();
                trail.sharedMaterial = runtimeSkidMat ? runtimeSkidMat : skidMaterial;
                trail.time = 20f;
                trail.minVertexDistance = 0.16f;
                trail.widthMultiplier = 0.30f;
                trail.alignment = LineAlignment.TransformZ;
                trail.startColor = Palette.TireSkidStart;
                trail.endColor = Palette.TireSkidClear;
                trail.shadowCastingMode = ShadowCastingMode.Off;
                trail.receiveShadows = false;
                trail.emitting = false;
                marks[i] = trail;
            }

            if (car && car.player)
            {
                screechAudio = gameObject.AddComponent<AudioSource>();
                screechClip = CreateScreechClip();
                screechAudio.clip = screechClip;
                screechAudio.loop = true;
                screechAudio.volume = 0f;
                screechAudio.Play();
            }
        }

        static AudioClip CreateScreechClip()
        {
            const int sr = 22050;
            const int n = 22050;
            float[] data = new float[n];
            var rng = new System.Random(404);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float noise = (float)rng.NextDouble() * 2f - 1f;
                lp = Mathf.Lerp(lp, noise, 0.22f);
                float tone = Mathf.Sin(t * Mathf.PI * 2f * 920f) * 0.35f + Mathf.Sin(t * Mathf.PI * 2f * 1380f) * 0.25f;
                data[i] = Mathf.Clamp((tone * 0.55f + (noise - lp) * 0.65f) * 0.45f, -0.8f, 0.8f);
            }
            // Crossfade seam for click-free looping.
            int seam = Mathf.RoundToInt(sr * 0.015f);
            for (int i = 0; i < seam; i++) {
                float alpha = (float)i / seam;
                data[i] = Mathf.Lerp(data[n - seam + i], data[i], alpha);
            }
            var clip = AudioClip.Create("Tire Screech", n, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        void LateUpdate()
        {
            if (!car || !car.body || !marks[0]) return;
            float drift = car.DriftAmount;
            float speed = car.Speed;
            float slipAngle = Mathf.Abs(car.SlipAngleDegrees);
            bool canEmit = car.race && car.race.CanDrive && speed > 18f && (drift > 0.12f || slipAngle > 8f || car.Handbrake);
            float intensity = canEmit ? Mathf.Clamp01(Mathf.Max(drift, Mathf.InverseLerp(7f, 26f, slipAngle))) : 0f;

            for (int i = 0; i < 2; i++)
            {
                var trail = marks[i];
                if (!canEmit)
                {
                    if (trail.emitting) trail.emitting = false;
                    emittingFromContact[i] = false;
                    continue;
                }

                var wheel = car.wheels[i + 2];
                bool grounded = wheel.GetGroundHit(out var hit);
                if (grounded)
                {
                    float travelled = emittingFromContact[i] ? Vector3.Distance(previousContact[i], hit.point) : 0f;
                    if (travelled > 8f) trail.Clear();
                    previousContact[i] = hit.point;
                    trail.transform.SetPositionAndRotation(hit.point + hit.normal * 0.045f,
                        Quaternion.LookRotation(hit.normal, transform.forward));
                }

                trail.emitting = grounded && intensity > 0.15f;
                emittingFromContact[i] = grounded && intensity > 0.08f;
            }

            if (screechAudio)
            {
                float gain = RaceDirector.EffectiveAudioGain * RaceDirector.SfxGain;
                float targetVol = canEmit ? gain * intensity * 0.12f : 0f;
                screechAudio.volume = Mathf.MoveTowards(screechAudio.volume, targetVol, Time.unscaledDeltaTime * 1.4f);
                screechAudio.pitch = Mathf.Lerp(0.86f, 1.24f, intensity);
            }
        }

        void OnEnable()
        {
            car = GetComponent<CarController>();
            for (int i = 0; i < 2; i++)
            {
                var trail = transform.Find("Rear tire skid " + i);
                if (trail) marks[i] = trail.GetComponent<TrailRenderer>();
            }
        }

        void OnDisable()
        {
            for (int i = 0; i < 2; i++)
            {
                if (marks[i]) { marks[i].emitting = false; marks[i].Clear(); }
                emittingFromContact[i] = false;
            }
            if (screechAudio) screechAudio.volume = 0f;
        }

        void OnDestroy()
        {
            if (runtimeSkidMat) Destroy(runtimeSkidMat);
            if (screechClip) Destroy(screechClip);
        }
    }
}
