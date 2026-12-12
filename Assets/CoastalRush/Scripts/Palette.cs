using UnityEngine;

namespace CoastalRush {
/// <summary>
/// Art bible and single-source color palette for CoastalRush.
/// 1. Subject: Sunlit coastal mountain touge with steel guardrails, turquoise surf, and a rear-drive sports coupe.
/// 2. Mood & Palette: Deep coastal slate UI glass paired with seafoam mint, warm trophy gold, and glacier ivory.
/// 3. Craft: Crisp corner-anchored telemetry, twin dark tire skids (zero smoke), amber sparks, unscaled UI motion.
/// </summary>
public static class Palette {
    // UI Panels & Typography
    public static readonly Color Ink = new Color(0.025f, 0.055f, 0.085f, 0.92f);
    public static readonly Color HudGlass = new Color(0.03f, 0.055f, 0.09f, 0.72f);
    public static readonly Color PanelMuted = new Color(0.10f, 0.17f, 0.21f, 1f);
    public static readonly Color TrackBg = new Color(1f, 1f, 1f, 0.15f);
    public static readonly Color Accent = new Color(0.25f, 0.94f, 0.78f, 1f);
    public static readonly Color AccentHighlight = new Color(0.70f, 0.90f, 0.85f, 1f);
    public static readonly Color AccentPressed = new Color(0.50f, 0.70f, 0.65f, 1f);
    public static readonly Color Gold = new Color(1.00f, 0.78f, 0.22f, 1f);
    public static readonly Color Danger = new Color(1.00f, 0.20f, 0.25f, 1f);
    public static readonly Color Light = new Color(0.95f, 0.97f, 0.98f, 1f);
    public static readonly Color SubtleText = new Color(0.72f, 0.80f, 0.86f, 0.92f);
    public static readonly Color ScreenFade = new Color(0.02f, 0.045f, 0.075f, 1f);
    public static readonly Color32 OutlineShadow = new Color32(0, 0, 0, 200);

    // Minimap
    public static readonly Color32 MapDisk = new Color32(17, 27, 45, 135);
    public static readonly Color32 MapRim = new Color32(210, 225, 244, 105);
    public static readonly Color32 MapRoad = new Color32(238, 244, 255, 210);
    public static readonly Color32 MapRoute = new Color32(155, 102, 255, 235);
    public static readonly Color32 MapArrow = new Color32(255, 255, 255, 255);

    // Garage Car Paints
    public static readonly Color[] CarPaints = {
        new Color(0.60f, 0.67f, 0.74f, 1f), // Glacier Silver-Pearl
        new Color(0.78f, 0.08f, 0.04f, 1f), // Rosso Corsa
        new Color(0.10f, 0.25f, 0.68f, 1f), // Cobalt Blue
        new Color(0.12f, 0.14f, 0.16f, 1f)  // Obsidian Carbon
    };

    public static readonly string[] CarPaintNames = {
        "BẠC BĂNG",
        "ĐỎ ROSSO",
        "XANH COBALT",
        "CARBON ĐEN"
    };

    // Vehicle Finishes & Effects
    public static readonly Color RimDark = new Color(0.035f, 0.04f, 0.045f, 1f);
    public static readonly Color RimAlloy = new Color(0.18f, 0.20f, 0.22f, 1f);
    public static readonly Color RimDarkEmit = new Color(0.05f, 0.05f, 0.05f, 1f);
    public static readonly Color RimAlloyEmit = new Color(0.08f, 0.08f, 0.08f, 1f);
    public static readonly Color CaliperRed = new Color(0.75f, 0.08f, 0.05f, 1f);
    public static readonly Color CaliperEmit = new Color(0.12f, 0.01f, 0.01f, 1f);
    public static readonly Color HeadlightEmit = new Color(1.10f, 1.25f, 1.55f, 1f);
    public static readonly Color BrakeIdleEmit = new Color(1.20f, 0.02f, 0.01f, 1f);
    public static readonly Color ShadowTint = Color.black;

    public static readonly Color TireSkidColor = new Color(0.02f, 0.02f, 0.025f, 0.72f);
    public static readonly Color TireSkidStart = new Color(1f, 1f, 1f, 0.78f);
    public static readonly Color TireSkidClear = new Color(1f, 1f, 1f, 0f);

    public static readonly Color SparkStart = new Color(1f, 0.35f, 0.05f, 0.9f);
    public static readonly Color SparkEnd = new Color(1f, 0.82f, 0.36f, 0.9f);

    // Roadside Foliage Tint
    public static readonly Color GrassFactorTint = new Color(1.45f, 1.65f, 1.15f, 1f);
    public static readonly Color GrassBaseTint = new Color(0.65f, 0.85f, 0.48f, 1f);
}
}
