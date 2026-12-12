using UnityEngine;

namespace CoastalRush {
/// <summary>
/// Real-world vehicle specifications, distinct handling curves, drivetrain parameters,
/// and model-specific tuning / upgrade packages ("đồ độ") for all 5 garage cars.
/// </summary>
public static class CarCatalog {
    public enum CarModelId {
        Porsche911GT3RS = 0,
        McLarenSenna = 1,
        FerrariSF90XX = 2,
        AstonMartinValkyrie = 3,
        McLaren750S = 4
    }

    public struct UpgradeKit {
        public string StageName;
        public string PartSummary;
        public float HpBonus;
        public float TopSpeedBonusKmh;
        public float DownforceBonus;
        public float AgilityBonus;
    }

    public struct Spec {
        public CarModelId Id;
        public string AssetPrefix;
        public string DisplayName;
        public string ShortBadge;
        public string Tagline;
        public string EngineSummary;
        public string AeroSummary;
        public string EngineKit;
        public float StageTireGain;
        public float StageBrakeGain;
        public float MassKg;
        public float Horsepower;
        public float MaxRpm;
        public float TopSpeedKmh;
        public float DriveTorque;
        public float BrakePower;
        public float DownforceGripBoost; // Extra high-speed cornering grip factor
        public float DriftAgility;       // Turn-in / slip responsiveness
        public float DriftGripStiffness; // Lateral hold in slide
        public float BasePitchHz;        // Fundamental exhaust harmonic frequency
        public int CylinderOrder;        // 6 = Flat-6, 8 = V8, 12 = V12
        public bool HasDrs;
        public bool HasActiveWing;
        public bool HasGroundEffect;
        public bool HasDampingMode;
        public Color FactoryPaint;
        public Color AccentTrim;
        public Color CaliperColor;
        public UpgradeKit[] Upgrades;    // 3 model-specific stages: 0 = Zin, 1 = Stage 1, 2 = Stage 2
    }

    public static readonly Spec[] Specs = {
        new Spec {
            Id = CarModelId.Porsche911GT3RS,
            AssetPrefix = "Porsche911GT3RS",
            DisplayName = "PORSCHE 911 GT3 RS (992)",
            ShortBadge = "GT3 RS",
            Tagline = "4.0L Flat-6 NA · 9.000 RPM · DRS & Phuộc chủ động",
            EngineSummary = "4.0L H6 N/A · 518 HP · 9.000 RPM · 1.450 kg",
            AeroSummary = "Cánh DRS kiểu F1 · Chỉnh phuộc vô lăng",
            EngineKit = "Akrapovič & Weissach Cup Kit",
            StageTireGain = 0.08f,
            StageBrakeGain = 0.10f,
            MassKg = 1450f,
            Horsepower = 518f,
            MaxRpm = 9000f,
            TopSpeedKmh = 296f,
            DriveTorque = 4650f,
            BrakePower = 26.0f,
            DownforceGripBoost = 0.30f,
            DriftAgility = 1.12f,
            DriftGripStiffness = 1.06f,
            BasePitchHz = 62f,
            CylinderOrder = 6,
            HasDrs = true,
            HasActiveWing = true,
            HasGroundEffect = false,
            HasDampingMode = true,
            FactoryPaint = new Color(0.76f, 0.78f, 0.80f, 1f), // Ice Grey Metallic
            AccentTrim = new Color(0.85f, 0.14f, 0.10f, 1f),   // Guards Red accents
            CaliperColor = new Color(0.92f, 0.72f, 0.08f, 1f), // PCCB Yellow calipers
            Upgrades = new[] {
                new UpgradeKit { StageName = "ZIN NHÀ MÁY", PartSummary = "Cấu hình GT3 RS 992 tiêu chuẩn (518 HP)", HpBonus = 0f, TopSpeedBonusKmh = 0f, DownforceBonus = 0f, AgilityBonus = 0f },
                new UpgradeKit { StageName = "STAGE 1 · AKRAPOVIČ", PartSummary = "Pô Titan Akrapovič + Lọc gió GT3 Cup (+38 HP)", HpBonus = 38f, TopSpeedBonusKmh = 12f, DownforceBonus = 0.05f, AgilityBonus = 0.05f },
                new UpgradeKit { StageName = "STAGE 2 · WEISSACH RS", PartSummary = "Gói Weissach Carbon + Cánh DRS Rộng (+75 HP)", HpBonus = 75f, TopSpeedBonusKmh = 24f, DownforceBonus = 0.12f, AgilityBonus = 0.10f }
            }
        },
        new Spec {
            Id = CarModelId.McLarenSenna,
            AssetPrefix = "McLarenSenna",
            DisplayName = "MCLAREN SENNA",
            ShortBadge = "SENNA",
            Tagline = "4.0L V8 Twin-Turbo · 789 HP · ~800 kg Downforce",
            EngineSummary = "4.0L V8 Twin-Turbo · 789 HP · 1.374 kg",
            AeroSummary = "Cánh gió chủ động cỡ lớn · Khuếch tán kép",
            EngineKit = "MSO Titanium & Senna GTR Map",
            StageTireGain = 0.09f,
            StageBrakeGain = 0.12f,
            MassKg = 1374f,
            Horsepower = 789f,
            MaxRpm = 8500f,
            TopSpeedKmh = 335f,
            DriveTorque = 5150f,
            BrakePower = 28.0f,
            DownforceGripBoost = 0.42f,
            DriftAgility = 1.05f,
            DriftGripStiffness = 1.12f,
            BasePitchHz = 54f,
            CylinderOrder = 8,
            HasDrs = false,
            HasActiveWing = true,
            HasGroundEffect = false,
            HasDampingMode = false,
            FactoryPaint = new Color(0.92f, 0.38f, 0.04f, 1f), // McLaren Papaya Spark
            AccentTrim = new Color(0.10f, 0.78f, 0.82f, 1f),   // Burton Cyan accent
            CaliperColor = new Color(0.92f, 0.38f, 0.04f, 1f),
            Upgrades = new[] {
                new UpgradeKit { StageName = "ZIN NHÀ MÁY", PartSummary = "Khí động học 800 kg lực ép nguyên bản (789 HP)", HpBonus = 0f, TopSpeedBonusKmh = 0f, DownforceBonus = 0f, AgilityBonus = 0f },
                new UpgradeKit { StageName = "STAGE 1 · MSO TITAN", PartSummary = "ECU Map MSO + Phanh Gốm CCM-R (+48 HP)", HpBonus = 48f, TopSpeedBonusKmh = 14f, DownforceBonus = 0.06f, AgilityBonus = 0.04f },
                new UpgradeKit { StageName = "STAGE 2 · SENNA GTR AERO", PartSummary = "Bộ khuếch tán GTR + Tăng áp kép (+96 HP)", HpBonus = 96f, TopSpeedBonusKmh = 26f, DownforceBonus = 0.14f, AgilityBonus = 0.09f }
            }
        },
        new Spec {
            Id = CarModelId.FerrariSF90XX,
            AssetPrefix = "FerrariSF90XX",
            DisplayName = "FERRARI SF90 XX STRADALE",
            ShortBadge = "SF90 XX",
            Tagline = "4.0L V8 Plug-in Hybrid · 1.016 HP · Cánh cố định XX",
            EngineSummary = "V8 Plug-in Hybrid · 1.016 HP · 1.560 kg",
            AeroSummary = "Cánh cố định XX · S-Duct & 3 Mô-tơ điện",
            EngineKit = "Hybrid HY-KERS & Fiorano XX",
            StageTireGain = 0.07f,
            StageBrakeGain = 0.10f,
            MassKg = 1560f,
            Horsepower = 1016f,
            MaxRpm = 8300f,
            TopSpeedKmh = 342f,
            DriveTorque = 5650f,
            BrakePower = 25.5f,
            DownforceGripBoost = 0.30f,
            DriftAgility = 1.02f,
            DriftGripStiffness = 1.04f,
            BasePitchHz = 60f,
            CylinderOrder = 8,
            HasDrs = false,
            HasActiveWing = false,
            HasGroundEffect = false,
            HasDampingMode = false,
            FactoryPaint = new Color(0.80f, 0.06f, 0.04f, 1f), // Rosso Corsa
            AccentTrim = new Color(0.96f, 0.78f, 0.14f, 1f),   // Giallo Modena stripe
            CaliperColor = new Color(0.94f, 0.75f, 0.10f, 1f),
            Upgrades = new[] {
                new UpgradeKit { StageName = "ZIN NHÀ MÁY", PartSummary = "Hệ truyền động Hybrid 3 mô-tơ tiêu chuẩn (1.016 HP)", HpBonus = 0f, TopSpeedBonusKmh = 0f, DownforceBonus = 0f, AgilityBonus = 0f },
                new UpgradeKit { StageName = "STAGE 1 · CORSA HY-KERS", PartSummary = "Nâng xung pin Hybrid + Cửa xả Inconel (+54 HP)", HpBonus = 54f, TopSpeedBonusKmh = 16f, DownforceBonus = 0.04f, AgilityBonus = 0.04f },
                new UpgradeKit { StageName = "STAGE 2 · FIORANO XX PRO", PartSummary = "ECU Fiorano Track + Cánh S-Duct XX (+105 HP)", HpBonus = 105f, TopSpeedBonusKmh = 28f, DownforceBonus = 0.10f, AgilityBonus = 0.08f }
            }
        },
        new Spec {
            Id = CarModelId.AstonMartinValkyrie,
            AssetPrefix = "AstonMartinValkyrie",
            DisplayName = "ASTON MARTIN VALKYRIE",
            ShortBadge = "VALKYRIE",
            Tagline = "6.5L Cosworth V12 · 11.100 RPM · Ground-Effect",
            EngineSummary = "6.5L V12 Cosworth · 1.160 HP · 11.100 RPM",
            AeroSummary = "Hầm gió gầm xe Venturi · Siêu nhẹ 1.270 kg",
            EngineKit = "Cosworth V12 Track & AMR Pro",
            StageTireGain = 0.10f,
            StageBrakeGain = 0.14f,
            MassKg = 1270f,
            Horsepower = 1160f,
            MaxRpm = 11100f,
            TopSpeedKmh = 358f,
            DriveTorque = 5750f,
            BrakePower = 29.0f,
            DownforceGripBoost = 0.48f,
            DriftAgility = 1.18f,
            DriftGripStiffness = 1.10f,
            BasePitchHz = 74f,
            CylinderOrder = 12,
            HasDrs = false,
            HasActiveWing = false,
            HasGroundEffect = true,
            HasDampingMode = false,
            FactoryPaint = new Color(0.05f, 0.28f, 0.22f, 1f), // Aston Martin Racing Green
            AccentTrim = new Color(0.76f, 0.92f, 0.16f, 1f),   // AMR Lime pinstripe
            CaliperColor = new Color(0.76f, 0.92f, 0.16f, 1f),
            Upgrades = new[] {
                new UpgradeKit { StageName = "ZIN NHÀ MÁY", PartSummary = "Cosworth V12 hút khí tự nhiên 11.100 RPM (1.160 HP)", HpBonus = 0f, TopSpeedBonusKmh = 0f, DownforceBonus = 0f, AgilityBonus = 0f },
                new UpgradeKit { StageName = "STAGE 1 · COSWORTH TRACK", PartSummary = "Cửa nạp F1 Ram-Air + Hầm Venturi Tối ưu (+60 HP)", HpBonus = 60f, TopSpeedBonusKmh = 15f, DownforceBonus = 0.08f, AgilityBonus = 0.05f },
                new UpgradeKit { StageName = "STAGE 2 · AMR PRO SPEC", PartSummary = "Gói AMR Pro F1 + Vòng tua 11.500 RPM (+120 HP)", HpBonus = 120f, TopSpeedBonusKmh = 30f, DownforceBonus = 0.16f, AgilityBonus = 0.10f }
            }
        },
        new Spec {
            Id = CarModelId.McLaren750S,
            AssetPrefix = "McLaren750S",
            DisplayName = "MCLAREN 750S",
            ShortBadge = "750S",
            Tagline = "4.0L V8 Twin-Turbo · 740 HP · Khung Carbon siêu nhẹ",
            EngineSummary = "4.0L V8 Twin-Turbo · 740 HP · 1.389 kg",
            AeroSummary = "Cánh gió chủ động liền khối · Drift nhanh nhạy",
            EngineKit = "MSO Twin-Turbo & 765LT Aero",
            StageTireGain = 0.08f,
            StageBrakeGain = 0.10f,
            MassKg = 1389f,
            Horsepower = 740f,
            MaxRpm = 8500f,
            TopSpeedKmh = 332f,
            DriveTorque = 5050f,
            BrakePower = 24.5f,
            DownforceGripBoost = 0.22f,
            DriftAgility = 1.22f,
            DriftGripStiffness = 0.94f,
            BasePitchHz = 56f,
            CylinderOrder = 8,
            HasDrs = false,
            HasActiveWing = true,
            HasGroundEffect = false,
            HasDampingMode = false,
            FactoryPaint = new Color(0.10f, 0.34f, 0.78f, 1f), // Coastal Blue
            AccentTrim = new Color(0.95f, 0.45f, 0.08f, 1f),   // McLaren Orange accent
            CaliperColor = new Color(0.95f, 0.45f, 0.08f, 1f),
            Upgrades = new[] {
                new UpgradeKit { StageName = "ZIN NHÀ MÁY", PartSummary = "Khung Carbon Monocage II tiêu chuẩn (740 HP)", HpBonus = 0f, TopSpeedBonusKmh = 0f, DownforceBonus = 0f, AgilityBonus = 0f },
                new UpgradeKit { StageName = "STAGE 1 · MSO EXHAUST", PartSummary = "Pô đơn trung tâm Titanium + Giảm trọng lượng (+42 HP)", HpBonus = 42f, TopSpeedBonusKmh = 14f, DownforceBonus = 0.04f, AgilityBonus = 0.06f },
                new UpgradeKit { StageName = "STAGE 2 · 765LT TRACK KIT", PartSummary = "Cánh gió rộng Longtail + Tăng áp Stage 2 (+85 HP)", HpBonus = 85f, TopSpeedBonusKmh = 26f, DownforceBonus = 0.10f, AgilityBonus = 0.12f }
            }
        }
    };

    public static Spec Get(int index) {
        if (Specs.Length == 0) return default;
        return Specs[Mathf.Clamp(index, 0, Specs.Length - 1)];
    }

    public static UpgradeKit GetUpgrade(int modelIndex, int stage) {
        var spec = Get(modelIndex);
        if (spec.Upgrades == null || spec.Upgrades.Length == 0) return default;
        return spec.Upgrades[Mathf.Clamp(stage, 0, spec.Upgrades.Length - 1)];
    }
}
}
