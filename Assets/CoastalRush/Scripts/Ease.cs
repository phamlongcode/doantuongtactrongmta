using UnityEngine;

namespace CoastalRush {
/// <summary>
/// Frame-rate-independent unscaled easing helpers for game feel and shell transitions.
/// </summary>
public static class Ease {
    public static float OutCubic(float t) {
        t = Mathf.Clamp01(t);
        float inv = 1f - t;
        return 1f - inv * inv * inv;
    }

    public static float OutBack(float t) {
        t = Mathf.Clamp01(t);
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float tm1 = t - 1f;
        return 1f + c3 * tm1 * tm1 * tm1 + c1 * tm1 * tm1;
    }

    public static float InOutSine(float t) {
        t = Mathf.Clamp01(t);
        return -(Mathf.Cos(Mathf.PI * t) - 1f) * 0.5f;
    }

    /// <summary>
    /// Smooth exponential damp that works identically whether timeScale is 1 or 0 (when unscaled is true).
    /// </summary>
    public static float Damp(float current, float target, float lambda, bool unscaled = true) {
        float dt = unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
        return Mathf.Lerp(current, target, 1f - Mathf.Exp(-lambda * dt));
    }

    public static Vector3 DampScale(Vector3 current, Vector3 target, float lambda, bool unscaled = true) {
        float dt = unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
        return Vector3.Lerp(current, target, 1f - Mathf.Exp(-lambda * dt));
    }
}
}
