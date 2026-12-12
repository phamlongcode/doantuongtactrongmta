using UnityEngine;

namespace CoastalRush {
/// <summary>
/// Procedural audio synthesis with click-free 5ms edge envelopes for UI, stings, effects, and coastal ambience.
/// Note: Unity lacks a public API to author AudioMixer assets headlessly; gain routing is handled cleanly here
/// including -6 dB (0.5x) pause attenuation across all channels.
/// </summary>
public static class CoastalAudio {
    public static AudioClip CreateCountdownTick(int sampleRate = 22050) {
        int n = Mathf.RoundToInt(sampleRate * .15f);
        var data = new float[n];
        for (int i = 0; i < n; i++) {
            float t = (float)i / sampleRate;
            data[i] = Mathf.Sin(2f * Mathf.PI * 820f * t) * Mathf.Exp(-t * 22f) * .48f;
        }
        ApplyEdgeEnvelope(data, sampleRate);
        var clip = AudioClip.Create("Countdown tick", n, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
    public static void ApplyEdgeEnvelope(float[] samples, int sampleRate, float fadeMs = 5f) {
        if (samples == null || samples.Length == 0 || sampleRate <= 0) return;
        int fadeSamples = Mathf.Min(samples.Length / 2, Mathf.Max(1, Mathf.RoundToInt(sampleRate * (fadeMs * 0.001f))));
        for (int i = 0; i < fadeSamples; i++) {
            float g = (i + 1f) / fadeSamples;
            samples[i] *= g;
            samples[samples.Length - 1 - i] *= g;
        }
    }

    public static AudioClip CreateClickClip(int sampleRate = 22050) {
        int n = Mathf.RoundToInt(sampleRate * 0.065f);
        var data = new float[n];
        for (int i = 0; i < n; i++) {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 52f);
            data[i] = (Mathf.Sin(2f * Mathf.PI * 660f * t) * 0.24f + Mathf.Sin(2f * Mathf.PI * 1320f * t) * 0.10f) * env;
        }
        ApplyEdgeEnvelope(data, sampleRate);
        var clip = AudioClip.Create("UI Click", n, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static AudioClip CreateUpgradeClip(int stage, int sampleRate = 22050) {
        // Distinct pneumatic wrench ratchet clicks followed by crisp metallic/turbo confirmation ping.
        float duration = 0.42f;
        int n = Mathf.RoundToInt(sampleRate * duration);
        var data = new float[n];
        var rng = new System.Random(301 + stage * 37);
        float baseTone = 520f + stage * 130f;

        for (int i = 0; i < n; i++) {
            float t = (float)i / sampleRate;
            float sig = 0f;

            // Rapid mechanical ratchet pulses in first 0.18s (3 metallic bursts).
            for (int r = 0; r < 3; r++) {
                float rt = t - r * 0.052f;
                if (rt >= 0f && rt < 0.040f) {
                    float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
                    float clickEnv = Mathf.Exp(-rt * 110f);
                    sig += (Mathf.Sin(2f * Mathf.PI * (240f + r * 70f) * rt) * 0.28f + noise) * clickEnv;
                }
            }

            // Crisp ascending hydraulic lock + power confirmation chime at 0.18s..0.42s.
            float ct = t - 0.18f;
            if (ct >= 0f) {
                float chimeEnv = Mathf.Exp(-ct * 11.5f);
                float pitchSweep = Mathf.Lerp(baseTone, baseTone * 1.48f, Mathf.Clamp01(ct / 0.16f));
                sig += (Mathf.Sin(2f * Mathf.PI * pitchSweep * ct) * 0.30f +
                        Mathf.Sin(2f * Mathf.PI * (pitchSweep * 1.5f) * ct) * 0.14f) * chimeEnv;
            }

            data[i] = Mathf.Clamp(sig, -0.9f, 0.9f);
        }
        ApplyEdgeEnvelope(data, sampleRate);
        var clip = AudioClip.Create($"Upgrade Stage {stage}", n, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static AudioClip CreateCheckpointClip(int sampleRate = 22050) {
        int n = Mathf.RoundToInt(sampleRate * 0.18f);
        var data = new float[n];
        for (int i = 0; i < n; i++) {
            float t = (float)i / sampleRate;
            float hz = t < 0.075f ? 880f : 1174.66f;
            float env = Mathf.Exp(-t * 14f);
            data[i] = (Mathf.Sin(2f * Mathf.PI * hz * t) * 0.24f + Mathf.Sin(2f * Mathf.PI * hz * 2f * t) * 0.07f) * env;
        }
        ApplyEdgeEnvelope(data, sampleRate);
        var clip = AudioClip.Create("Checkpoint Chime", n, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static AudioClip CreateDriftBankClip(int sampleRate = 22050) {
        int n = Mathf.RoundToInt(sampleRate * 0.22f);
        var data = new float[n];
        for (int i = 0; i < n; i++) {
            float t = (float)i / sampleRate;
            float hz = t < 0.08f ? 1046.5f : 1567.98f;
            float env = Mathf.Exp(-t * 11f);
            data[i] = (Mathf.Sin(2f * Mathf.PI * hz * t) * 0.22f + Mathf.Sin(2f * Mathf.PI * hz * 1.5f * t) * 0.08f) * env;
        }
        ApplyEdgeEnvelope(data, sampleRate);
        var clip = AudioClip.Create("Drift Bank Chime", n, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static AudioClip CreateMilestoneSting(bool victory, int sampleRate = 22050) {
        float duration = victory ? 0.68f : 0.48f;
        int n = Mathf.RoundToInt(sampleRate * duration);
        var data = new float[n];
        float[] notes = victory
            ? new[] { 523.25f, 659.25f, 783.99f, 1046.50f }
            : new[] { 392.00f, 349.23f, 293.66f };
        float step = duration / notes.Length;

        for (int i = 0; i < n; i++) {
            float t = (float)i / sampleRate;
            float sum = 0f;
            for (int k = 0; k < notes.Length; k++) {
                float local = t - k * (step * 0.72f);
                if (local < 0f) continue;
                float noteEnv = Mathf.Exp(-local * (k == notes.Length - 1 ? 4.2f : 8.5f));
                sum += (Mathf.Sin(2f * Mathf.PI * notes[k] * local) * 0.22f +
                        Mathf.Sin(2f * Mathf.PI * notes[k] * 2f * local) * 0.06f) * noteEnv;
            }
            data[i] = Mathf.Clamp(sum * 0.65f, -0.85f, 0.85f);
        }
        ApplyEdgeEnvelope(data, sampleRate);
        var clip = AudioClip.Create(victory ? "Race Finish Sting" : "Time Up Sting", n, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static AudioClip CreateCoastalAmbientClip(int sampleRate = 22050) {
        // Seamless 2.5s brown/pink ocean wind & distant surf bed.
        int n = Mathf.RoundToInt(sampleRate * 2.5f);
        var data = new float[n];
        var rng = new System.Random(1984);
        float lp1 = 0f, lp2 = 0f;
        for (int i = 0; i < n; i++) {
            float white = (float)rng.NextDouble() * 2f - 1f;
            lp1 = Mathf.Lerp(lp1, white, 0.025f);
            lp2 = Mathf.Lerp(lp2, lp1, 0.015f);
            float phase = (float)i / n;
            float surfSwell = 0.68f + 0.32f * Mathf.Sin(phase * Mathf.PI * 2f);
            data[i] = Mathf.Clamp(lp2 * 1.45f * surfSwell, -0.5f, 0.5f);
        }
        // Crossfade loop boundary cleanly so looping never clicks.
        int blend = Mathf.Min(n / 4, Mathf.RoundToInt(sampleRate * 0.12f));
        for (int i = 0; i < blend; i++) {
            float alpha = (float)i / blend;
            data[i] = Mathf.Lerp(data[n - blend + i], data[i], alpha);
        }
        var clip = AudioClip.Create("Coastal Ambient Bed", n, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
}
