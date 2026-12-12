using UnityEngine;
using UnityEngine.UI;

namespace CoastalRush {
// A lightweight speed dial drawn directly on the existing HUD canvas.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SpeedDial : MaskableGraphic {
    public CarController car;
    float displayedSpeed;
    float displayedLimit;
    protected override void Awake() { base.Awake(); raycastTarget = false; }
    void Update() {
        if (!car) return;
        float speed = car.Speed;
        float limit = Mathf.Max(1f, car.TunedTopSpeed);
        if (Mathf.Abs(speed - displayedSpeed) < .1f && Mathf.Approximately(limit, displayedLimit)) return;
        displayedSpeed = speed; displayedLimit = limit; SetVerticesDirty();
    }
    protected override void OnPopulateMesh(VertexHelper vh) {
        vh.Clear();
        float radius = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) * .46f;
        Vector2 center = rectTransform.rect.center;
        const float start = 220f, sweep = 260f;
        float normalized = Mathf.Clamp01(displayedSpeed / Mathf.Max(1f, displayedLimit));
        Color32 inactive = new Color32(225, 235, 244, 55);
        Color32 active = new Color32(244, 249, 255, 230);
        for (int i = 0; i < 65; i++) {
            float t = i / 64f, angle = (start - sweep * t) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            bool major = i % 8 == 0;
            float inner = radius - (major ? 13f : 7f);
            Color32 color = t <= normalized ? (t > .87f ? new Color32(255, 75, 92, 245) : active) : inactive;
            Line(vh, center + direction * inner, center + direction * radius, major ? 2f : 1.1f, color);
        }
        for (int i = 0; i < 80; i++) {
            float a = i / 80f, b = (i + 1) / 80f;
            float angleA = (start - sweep * a) * Mathf.Deg2Rad;
            float angleB = (start - sweep * b) * Mathf.Deg2Rad;
            Vector2 p = center + new Vector2(Mathf.Cos(angleA), Mathf.Sin(angleA)) * (radius + 5f);
            Vector2 q = center + new Vector2(Mathf.Cos(angleB), Mathf.Sin(angleB)) * (radius + 5f);
            Color32 color = b <= normalized ? (b > .87f ? new Color32(255, 68, 88, 235) : active) : new Color32(230, 240, 248, 34);
            Line(vh, p, q, b <= normalized ? 3f : 1.1f, color);
        }
        float needleAngle = (start - sweep * normalized) * Mathf.Deg2Rad;
        Vector2 needle = new Vector2(Mathf.Cos(needleAngle), Mathf.Sin(needleAngle));
        Line(vh, center + needle * (radius - 20f), center + needle * (radius + 8f), 3f, new Color32(255, 72, 91, 255));
    }
    static void Line(VertexHelper vh, Vector2 a, Vector2 b, float width, Color32 color) {
        Vector2 d = b-a;
        if (d.sqrMagnitude < .001f) return;
        Vector2 n = new Vector2(-d.y,d.x).normalized * (width*.5f);
        int v = vh.currentVertCount;
        vh.AddVert(a-n,color,Vector2.zero); vh.AddVert(a+n,color,Vector2.zero);
        vh.AddVert(b+n,color,Vector2.zero); vh.AddVert(b-n,color,Vector2.zero);
        vh.AddTriangle(v,v+1,v+2); vh.AddTriangle(v,v+2,v+3);
    }
}
}
