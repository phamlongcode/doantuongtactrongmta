using UnityEngine;

namespace CoastalRush {
/// <summary>
/// Selectable driver characters with racing gear colors and driving perks.
/// </summary>
public static class DriverCatalog {
    public struct Spec {
        public string DisplayName;
        public string RoleTitle;
        public string PerkSummary;
        public Color SuitColor;
        public Color HelmetColor;
        public Color VisorColor;
        public float DriftPointMultiplier;
        public float TopSpeedBonusKmh;
        public float CornerGripBonus;
        public float SteerResponseBonus;
    }

    public static readonly Spec[] Drivers = {
        new Spec {
            DisplayName = "KAI VANCE",
            RoleTitle = "Touge Drift King",
            PerkSummary = "+15% Điểm Drift",
            SuitColor = new Color(0.08f, 0.36f, 0.38f, 1f),
            HelmetColor = new Color(0.90f, 0.94f, 0.96f, 1f),
            VisorColor = new Color(0.18f, 0.92f, 0.78f, 1f),
            DriftPointMultiplier = 1.15f,
            TopSpeedBonusKmh = 0f,
            CornerGripBonus = 0f,
            SteerResponseBonus = 0.04f
        },
        new Spec {
            DisplayName = "MARCUS COLE",
            RoleTitle = "Track Specialist",
            PerkSummary = "+6% Độ Bám Cua",
            SuitColor = new Color(0.68f, 0.10f, 0.08f, 1f),
            HelmetColor = new Color(0.12f, 0.13f, 0.16f, 1f),
            VisorColor = new Color(1.00f, 0.75f, 0.18f, 1f),
            DriftPointMultiplier = 1.0f,
            TopSpeedBonusKmh = 0f,
            CornerGripBonus = 0.06f,
            SteerResponseBonus = 0.02f
        },
        new Spec {
            DisplayName = "ALEX MERCER",
            RoleTitle = "Highway Ace",
            PerkSummary = "+10 KM/H Tốc Độ Tối Đa",
            SuitColor = new Color(0.15f, 0.22f, 0.56f, 1f),
            HelmetColor = new Color(0.94f, 0.76f, 0.16f, 1f),
            VisorColor = new Color(0.15f, 0.18f, 0.24f, 1f),
            DriftPointMultiplier = 1.0f,
            TopSpeedBonusKmh = 10f,
            CornerGripBonus = 0f,
            SteerResponseBonus = 0f
        },
        new Spec {
            DisplayName = "CHLOE REID",
            RoleTitle = "Pro Aero Racer",
            PerkSummary = "+12% Độ Nhạy Đánh Lái",
            SuitColor = new Color(0.32f, 0.14f, 0.48f, 1f),
            HelmetColor = new Color(0.95f, 0.96f, 0.98f, 1f),
            VisorColor = new Color(0.86f, 0.34f, 0.98f, 1f),
            DriftPointMultiplier = 1.05f,
            TopSpeedBonusKmh = 3f,
            CornerGripBonus = 0.03f,
            SteerResponseBonus = 0.12f
        }
    };

    public static Spec Get(int index) {
        if (Drivers.Length == 0) return default;
        return Drivers[Mathf.Clamp(index, 0, Drivers.Length - 1)];
    }
}
}
