using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CoastalRush {
public class RaceDirector : MonoBehaviour {
    public enum State { Title, Countdown, Driving, Paused, Finished }
    public enum Mode { Race, TimeTrial, FreeDrive }
    public State state = State.Title;
    public Mode mode;
    public Vector3[] route;
    public CarController[] cars;
    public Transform[] gates;
    public CameraRig rig;
    public TMP_FontAsset font;
    public Material gateIdle, gateActive;
    public GameObject[] carModelPrefabs;
    public State beforePause;
    public float elapsed, countdown;
    public int[] progress;
    public int laps = 2;

    public int LastSafeNode => progress == null || gates == null || gates.Length == 0 || route == null || route.Length == 0
        ? 0
        : ((progress[0] % gates.Length) * (route.Length / gates.Length)) % route.Length;
    public bool CanDrive => state == State.Driving;
    public bool IsGarageOpen => settings && settings.activeSelf;
    public bool IsCharacterTabOpen => characterTab && characterTab.activeSelf;
    public bool IsTrackTabOpen => trackTab && trackTab.activeSelf;
    public static float AudioGain = 0.65f;
    public static float SfxGain = 1.0f;
    public static float AmbientGain = 0.45f;
    public static bool PausedGlobal;
    public static float EffectiveAudioGain => AudioGain * (PausedGlobal ? 0.5f : 1.0f);

    Canvas canvas;
    GameObject title, hud, pause, result, settings, characterTab, trackTab, driftPanel, pauseButton;
    GameObject titleDefaultBtn, pauseDefaultBtn, resultDefaultBtn, settingsDefaultBtn, charDefaultBtn, trackDefaultBtn;
    UnityEngine.UI.Image[] driverCardBgs, trackCardBgs;
    RectTransform titlePromptRect, driftPanelRect, resultPanelRect;
    UnityEngine.UI.Image fadeOverlay;
    TMP_Text speedText, statsText, messageText, timeText, resultText, modeText, bestText, paintText, volumeText, gearText;
    TMP_Text carModelText, carSpecText, suspensionText, hudSpecText;
    TMP_Text tireButtonText, brakeButtonText;
    TMP_Text engineDetailText, tireDetailText, brakeDetailText, suspensionDetailText;
    TMP_Text experienceText, garageNoticeText;
    TMP_Text driftScoreText, driftLabelText, totalDriftText;
    AudioSource uiSound, ambientSound, countdownSound;
    AudioClip click, checkpoint, bankClip, finishWinClip, finishLoseClip, ambientClip, countdownClip;
    AudioClip[] upgradeClips;
    GarageShowroom showroom;
    Vector3[] defaultRoute;
    bool resumeCounting;
    State resumeTarget;
    float savedStartCountdown;
    int lastCountdownSecond;
    int colorIndex, modelIndex, driverIndex, trackIndex;
    TMP_Text driverTitleText, driverDetailText, trackTitleText, trackDetailText;
    TMP_Text garageDriverText;
    const string ExperienceKey = "cr.experience.balance";
    const int InitialExperience = 50000;
    int experience;

    // Forza-inspired live drift chain scoring & unscaled UI feedback timers.
    float driftChainScore, driftChainTime, driftGraceTimer, driftDisplayFade;
    float displayedDriftPoints, driftBankPop, screenFadeAlpha, resultPopTimer;
    int totalDriftPoints;

    void Start() {
        if (route == null || route.Length < 16 || cars == null || cars.Length == 0 || gates == null || gates.Length < 2) {
            Debug.LogError("CoastalRush scene is incomplete. Run Tools/Coastal Rush/Build Coast.");
            enabled = false;
            return;
        }
        state = State.Title;
        mode = Mode.Race;
        PausedGlobal = false;
        elapsed = 0f;
        countdown = 0f;
        Time.timeScale = 1f;
        defaultRoute = (Vector3[])route.Clone();
        if (!TryGetComponent<RoadsideVegetation>(out _)) gameObject.AddComponent<RoadsideVegetation>();
        showroom = GetComponent<GarageShowroom>();
        if (!showroom) showroom = gameObject.AddComponent<GarageShowroom>();
        showroom.EnsureBuilt();
        AudioGain = Mathf.Clamp01(PlayerPrefs.GetFloat("cr.volume", 0.65f));
        if (!PlayerPrefs.HasKey(ExperienceKey)) {
            PlayerPrefs.SetInt(ExperienceKey, InitialExperience);
            PlayerPrefs.Save();
        }
        experience = Mathf.Max(0, PlayerPrefs.GetInt(ExperienceKey));
        modelIndex = Mathf.Clamp(PlayerPrefs.GetInt("cr.model", 0), 0, CarCatalog.Specs.Length - 1);
        driverIndex = Mathf.Clamp(PlayerPrefs.GetInt("cr.driver", 0), 0, DriverCatalog.Drivers.Length - 1);
        trackIndex = Mathf.Clamp(PlayerPrefs.GetInt("cr.track", 0), 0, TrackCatalog.Tracks.Length - 1);
        bool importLegacy = !PlayerPrefs.HasKey("cr.garage.imported");
        LoadSetup(importLegacy);
        if (importLegacy) {
            PlayerPrefs.SetInt("cr.garage.imported", 1);
            SaveSetup();
        }
        ApplyGarageModelsAndPaints();
        if (trackIndex != 0) ApplySelectedTrack(true);
        progress = new int[cars.Length];
        uiSound = gameObject.AddComponent<AudioSource>();
        uiSound.playOnAwake = false;
        countdownSound = gameObject.AddComponent<AudioSource>();
        countdownSound.playOnAwake = false;
        countdownSound.ignoreListenerPause = true;
        countdownClip = CoastalAudio.CreateCountdownTick();
        click = CoastalAudio.CreateClickClip();
        checkpoint = CoastalAudio.CreateCheckpointClip();
        bankClip = CoastalAudio.CreateDriftBankClip();
        finishWinClip = CoastalAudio.CreateMilestoneSting(true);
        finishLoseClip = CoastalAudio.CreateMilestoneSting(false);
        upgradeClips = new[] {
            CoastalAudio.CreateUpgradeClip(0),
            CoastalAudio.CreateUpgradeClip(1),
            CoastalAudio.CreateUpgradeClip(2)
        };
        ambientClip = CoastalAudio.CreateCoastalAmbientClip();
        ambientSound = gameObject.AddComponent<AudioSource>();
        ambientSound.clip = ambientClip;
        ambientSound.loop = true;
        ambientSound.volume = EffectiveAudioGain * AmbientGain * 0.22f;
        ambientSound.Play();
        BuildUI();
        ResetGrid();
        SetPanels();
        TriggerScreenFade(0.85f);
    }

    void Signal(AudioClip c) {
        if (uiSound && c) uiSound.PlayOneShot(c, EffectiveAudioGain * SfxGain);
    }

    void TriggerScreenFade(float alpha = 0.8f) {
        screenFadeAlpha = Mathf.Clamp01(alpha);
        if (fadeOverlay) {
            var c = Palette.ScreenFade;
            c.a = screenFadeAlpha;
            fadeOverlay.color = c;
        }
    }

    void Update() {
        var k = Keyboard.current;
        if (k != null && k.escapeKey.wasPressedThisFrame) {
            if (IsGarageOpen || IsCharacterTabOpen || IsTrackTabOpen) CloseSubTabs();
            else if (state == State.Paused) Resume();
            else if (state == State.Driving || state == State.Countdown) Pause();
        }
        if (state == State.Countdown) {
            countdown -= resumeCounting ? Time.unscaledDeltaTime : Time.deltaTime;
            int second = Mathf.CeilToInt(countdown);
            if (resumeCounting && second > 0 && second != lastCountdownSecond) PlayCountdownTick(second);
            messageText.text = countdown > 0 ? second.ToString() : "";
            if (countdown <= 0) {
                if (resumeCounting) {
                    resumeCounting = false;
                    Time.timeScale = 1f;
                    state = resumeTarget;
                    if (state == State.Countdown) countdown = savedStartCountdown;
                } else state = State.Driving;
                if (state != State.Countdown) messageText.text = "";
            }
        }
        if (state == State.Driving) {
            elapsed += Time.deltaTime;
            if (mode != Mode.FreeDrive) {
                for (int i = 0; i < cars.Length; i++) {
                    if (i > 0 && mode != Mode.Race) continue;
                    CheckGate(i);
                }
            }
            if (mode == Mode.TimeTrial && elapsed > 240f) Finish(false);
            UpdateDriftScore(Time.deltaTime);
        }

        if (hud.activeSelf) {
            var playerCar = cars[0];
            float speed = playerCar.Speed;
            speedText.text = Mathf.RoundToInt(speed).ToString();
            int gear = playerCar.CurrentGear;
            gearText.text = gear == 0 ? "R" : gear.ToString();
            if (hudSpecText) {
                var spec = CarCatalog.Get(playerCar.modelIndex);
                string tag = playerCar.DrsActive ? "DRS MỞ"
                    : (spec.HasDampingMode ? $"PHUỘC {SuspName(playerCar.suspensionMode)}"
                    : $"{Mathf.RoundToInt(playerCar.CurrentRpm / 100f) * 100:N0} RPM");
                hudSpecText.text = tag;
                hudSpecText.color = playerCar.DrsActive ? Palette.Gold : Palette.Accent;
            }

            timeText.text = FormatTime(elapsed);
            int position = 1;
            for (int i = 1; i < cars.Length; i++)
                if (progress[i] > progress[0] || (progress[i] == progress[0] && DistanceToNext(i) < DistanceToNext(0)))
                    position++;

            displayedDriftPoints = Ease.Damp(displayedDriftPoints, totalDriftPoints, 12f, true);
            int shownDrift = Mathf.RoundToInt(displayedDriftPoints);
            statsText.text = mode == Mode.FreeDrive
                ? $"KHÁM PHÁ CUNG ĐƯỜNG    •    DRIFT  {shownDrift:N0}"
                : mode == Mode.Race
                    ? $"VỊ TRÍ  {position} / {cars.Length}    •    VÒNG  {Mathf.Min(laps, progress[0] / gates.Length + 1)} / {laps}"
                    : $"CỘT MỐC  {progress[0]} / {gates.Length * laps}    •    GIỚI HẠN  04:00";

            modeText.text = mode == Mode.Race ? TrackCatalog.Get(trackIndex).DisplayName : mode == Mode.TimeTrial ? "ĐUA TÍNH GIỜ" : "LÁI TỰ DO";
            UpdateDriftHUD();
        }

        // Unscaled screen fade & UI motion feel.
        if (fadeOverlay && screenFadeAlpha > 0.001f) {
            screenFadeAlpha = Mathf.MoveTowards(screenFadeAlpha, 0f, Time.unscaledDeltaTime / 0.30f);
            var fc = Palette.ScreenFade;
            fc.a = Ease.OutCubic(screenFadeAlpha);
            fadeOverlay.color = fc;
        }
        if (titlePromptRect && state == State.Title && !settings.activeSelf) {
            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 3.2f) * 0.022f;
            titlePromptRect.localScale = new Vector3(pulse, pulse, 1f);
        }
        if (resultPanelRect && state == State.Finished && resultPopTimer < 1f) {
            resultPopTimer = Mathf.MoveTowards(resultPopTimer, 1f, Time.unscaledDeltaTime * 3.6f);
            float pop = Mathf.Lerp(0.88f, 1f, Ease.OutBack(resultPopTimer));
            resultPanelRect.localScale = new Vector3(pop, pop, 1f);
        }

        PausedGlobal = state == State.Paused;
        if (uiSound) uiSound.volume = state == State.Paused ? 0.5f : 1f;
        if (ambientSound) {
            float speedFactor = CanDrive ? Mathf.Clamp01(cars[0].Speed / 220f) * 0.10f : 0f;
            ambientSound.volume = Ease.Damp(ambientSound.volume, EffectiveAudioGain * AmbientGain * (0.20f + speedFactor), 8f, true);
        }
    }

    void UpdateDriftScore(float dt) {
        var car = cars[0];
        bool activeDrift = car.IsDrifting && car.Speed > 28f && Mathf.Abs(car.SlipAngleDegrees) > 6f;
        if (activeDrift) {
            driftChainTime += dt;
            driftGraceTimer = 1.6f;
            driftDisplayFade = 1f;
            float angleFactor = Mathf.Clamp(Mathf.Abs(car.SlipAngleDegrees) / 22f, 0.5f, 2.2f);
            float speedFactor = Mathf.Clamp(car.Speed / 70f, 0.5f, 2.5f);
            driftChainScore += 280f * angleFactor * speedFactor * dt;
        } else if (driftChainScore > 0f) {
            driftGraceTimer -= dt;
            if (driftGraceTimer <= 0f) {
                int mult = Mathf.Clamp(1 + Mathf.FloorToInt(driftChainTime / 2.2f), 1, 5);
                int banked = Mathf.RoundToInt(driftChainScore * mult * DriverCatalog.Get(driverIndex).DriftPointMultiplier);
                if (banked >= 50) {
                    totalDriftPoints += banked;
                    driftBankPop = 1f;
                    Signal(bankClip);
                }
                driftChainScore = 0f;
                driftChainTime = 0f;
            }
        } else {
            driftDisplayFade = Mathf.MoveTowards(driftDisplayFade, 0f, dt * 2.5f);
        }
    }

    void UpdateDriftHUD() {
        if (!driftPanel) return;
        driftBankPop = Mathf.MoveTowards(driftBankPop, 0f, Time.unscaledDeltaTime * 3.5f);
        bool visible = state == State.Driving && (driftChainScore > 15f || driftDisplayFade > 0.05f);
        if (driftPanel.activeSelf != visible) driftPanel.SetActive(visible);
        if (visible) {
            if (driftPanelRect) {
                float targetScale = 1f + driftBankPop * 0.14f;
                driftPanelRect.localScale = Ease.DampScale(driftPanelRect.localScale, new Vector3(targetScale, targetScale, 1f), 14f, true);
            }
            if (driftChainScore > 15f) {
                float mult = Mathf.Clamp(1f + Mathf.Floor(driftChainTime / 2.2f) * 0.5f, 1f, 5f);
                driftScoreText.text = $"{Mathf.RoundToInt(driftChainScore):N0}  <size=26><color=#FFFFFF>x{mult:0.0}</color></size>";
                driftLabelText.text = cars[0].IsDrifting ? "DRIFT!" : "GIỮ CHUỖI...";
            }
            totalDriftText.text = $"TỔNG DRIFT: {Mathf.RoundToInt(displayedDriftPoints):N0}";
        }
    }

    float DistanceToNext(int i) => Vector3.Distance(cars[i].transform.position, gates[(progress[i] + 1) % gates.Length].position);

    void CheckGate(int i) {
        int next = (progress[i] + 1) % gates.Length;
        var g = gates[next];
        var p = cars[i].transform.position;
        if (Vector3.Distance(p, g.position) < 11f && Vector3.Dot(cars[i].transform.forward, g.forward) > 0.1f) {
            progress[i]++;
            if (i == 0) {
                Signal(checkpoint);
                UpdateGates();
                if (progress[0] >= gates.Length * laps) Finish(true);
            }
        }
    }

    public void Begin(int selected) {
        mode = (Mode)Mathf.Clamp(selected, 0, 2);
        if (settings) settings.SetActive(false);
        if (characterTab) characterTab.SetActive(false);
        if (trackTab) trackTab.SetActive(false);
        if (showroom) showroom.SetMode(false, false, cars[0]);
        Time.timeScale = 1f;
        elapsed = 0f;
        countdown = 3f;
        resumeCounting = false;
        PausedGlobal = false;
        driftChainScore = 0f;
        driftChainTime = 0f;
        driftGraceTimer = 0f;
        driftDisplayFade = 0f;
        driftBankPop = 0f;
        displayedDriftPoints = 0f;
        totalDriftPoints = 0;
        Array.Clear(progress, 0, progress.Length);
        ResetGrid();
        state = mode == Mode.FreeDrive ? State.Driving : State.Countdown;
        SetPanels();
        UpdateGates();
        TriggerScreenFade(0.85f);
        Signal(click);
    }

    void ResetGrid() {
        for (int i = 0; i < cars.Length; i++) {
            Vector3 start = route[0];
            var tangent = (route[1] - start).normalized;
            var side = Vector3.Cross(Vector3.up, tangent);
            cars[i].Place(start - tangent * (5 + i / 2 * 6) + side * (i % 2 == 0 ? -2.1f : 2.1f) + Vector3.up * 0.75f, Quaternion.LookRotation(tangent));
            cars[i].nextNode = 1;
            cars[i].aiSpeed = 40f + i * 2.5f;
            cars[i].gameObject.SetActive(i == 0 || mode == Mode.Race);
        }
    }

    public void Pause() {
        if (state != State.Driving && state != State.Countdown) return;
        if (!resumeCounting) {
            resumeTarget = state;
            savedStartCountdown = countdown;
        }
        beforePause = state;
        resumeCounting = false;
        state = State.Paused;
        PausedGlobal = true;
        Time.timeScale = 0f;
        SetPanels();
    }
    void PlayCountdownTick(int second) {
        lastCountdownSecond = second;
        countdownSound.pitch = 1f + (3 - second) * .12f;
        countdownSound.PlayOneShot(countdownClip, AudioGain * SfxGain);
    }
    public void Resume() {
        if (state != State.Paused) return;
        PausedGlobal = false;
        resumeCounting = true;
        countdown = 3f;
        state = State.Countdown;
        messageText.text = "3";
        PlayCountdownTick(3);
        SetPanels();
    }
    public void ReturnTitle() {
        resumeCounting = false;
        if (countdownSound) countdownSound.Stop();
        Time.timeScale = 1f; PausedGlobal = false; state = State.Title;
        if (settings) settings.SetActive(false);
        if (characterTab) characterTab.SetActive(false);
        if (trackTab) trackTab.SetActive(false);
        if (showroom) showroom.SetMode(false, false, cars[0]);
        ResetGrid(); SetPanels(); TriggerScreenFade(0.85f);
    }

    public void OpenGarage() {
        if (!settings) return;
        if (characterTab) characterTab.SetActive(false);
        if (trackTab) trackTab.SetActive(false);
        settings.SetActive(true);
        if (showroom) {
            showroom.SetMode(true, false, cars[0]);
            showroom.UpdateDriverLook(DriverCatalog.Get(driverIndex), driverIndex);
            showroom.ApplyUpgradeVisuals(cars[0]);
        }
        RefreshGarageLabels();
        TriggerScreenFade(0.45f);
        SetPanels();
    }

    public void OpenCharacterTab() {
        if (!characterTab) return;
        if (settings) settings.SetActive(false);
        if (trackTab) trackTab.SetActive(false);
        characterTab.SetActive(true);
        if (showroom) {
            showroom.SetMode(true, true, cars[0]);
            showroom.UpdateDriverLook(DriverCatalog.Get(driverIndex), driverIndex);
            showroom.ApplyUpgradeVisuals(cars[0]);
        }
        RefreshGarageLabels();
        TriggerScreenFade(0.45f);
        SetPanels();
    }

    public void OpenTrackTab() {
        if (!trackTab) return;
        if (settings) settings.SetActive(false);
        if (characterTab) characterTab.SetActive(false);
        if (showroom) showroom.SetMode(false, false, cars[0]);
        ResetGrid();
        trackTab.SetActive(true);
        RefreshGarageLabels();
        TriggerScreenFade(0.45f);
        SetPanels();
    }

    public void CloseSubTabs() {
        if (settings) settings.SetActive(false);
        if (characterTab) characterTab.SetActive(false);
        if (trackTab) trackTab.SetActive(false);
        if (showroom) showroom.SetMode(false, false, cars[0]);
        ResetGrid();
        TriggerScreenFade(0.45f);
        SetPanels();
    }

    public void CloseGarage() => CloseSubTabs();

    public void Finish(bool complete) {
        if (state != State.Driving) return;
        state = State.Finished;
        resultPopTimer = 0f;
        int place = 1;
        for (int i = 1; i < cars.Length; i++)
            if (progress[i] >= gates.Length * laps) place++;
        int award = mode == Mode.Race ? (place == 1 ? 1500 : place == 2 ? 1000 : place == 3 ? 700 : 500)
            : mode == Mode.TimeTrial ? (complete ? 1000 : 300) : 0;
        experience = (int)Math.Min(int.MaxValue, (long)experience + award);
        PlayerPrefs.SetInt(ExperienceKey, experience);
        string key = $"cr.best.{(int)mode}.{trackIndex}";
        float best = PlayerPrefs.GetFloat(key, float.MaxValue);
        bool record = complete && elapsed < best;
        if (record) PlayerPrefs.SetFloat(key, elapsed);
        PlayerPrefs.Save();
        resultText.text = (complete ? (mode == Mode.Race ? $"VỀ ĐÍCH  #{place}" : "HOÀN THÀNH") : "HẾT THỜI GIAN")
            + "\n<size=28>" + FormatTime(elapsed) + (record ? "   •   KỶ LỤC MỚI" : "")
            + $"\nDRIFT: {totalDriftPoints:N0} ĐIỂM"
            + $"\n<color=#40F0C7>+{award:N0} EXP</color>   •   TỔNG {experience:N0} EXP</size>";
        SetPanels();
        TriggerScreenFade(0.45f);
        Signal(complete ? finishWinClip : finishLoseClip);
    }

    public void ToggleCamera() { rig.hood = !rig.hood; }

    static string SuspName(int m) => m == 0 ? "TRACK" : m == 1 ? "SPORT" : "DRIFT";

    GameObject GetCarPrefab(int idx) {
        if (carModelPrefabs != null && idx >= 0 && idx < carModelPrefabs.Length && carModelPrefabs[idx])
            return carModelPrefabs[idx];
        return null;
    }

    void ApplyGarageModelsAndPaints() {
        var playerPrefab = GetCarPrefab(modelIndex);
        cars[0].driverIndex = driverIndex;
        if (playerPrefab) cars[0].ApplyCarModel(modelIndex, playerPrefab);
        ApplyPaint();
        if (showroom) {
            showroom.ApplyUpgradeVisuals(cars[0]);
            showroom.UpdateDriverLook(DriverCatalog.Get(driverIndex), driverIndex);
            if (IsGarageOpen) cars[0].Place(showroom.CarAnchor.position + Vector3.up * 0.45f, showroom.CarAnchor.rotation);
        }

        // Assign distinct real-world supercars to rivals so the coastal grid showcases the full roster.
        for (int i = 1; i < cars.Length; i++) {
            int rivalModel = (modelIndex + i) % CarCatalog.Specs.Length;
            var rivalPrefab = GetCarPrefab(rivalModel);
            if (rivalPrefab) cars[i].ApplyCarModel(rivalModel, rivalPrefab);
            cars[i].SetPaint(CarCatalog.Get(rivalModel).FactoryPaint);
        }
        RefreshGarageLabels();
    }

    public void SelectDriver(int idx) {
        driverIndex = ((idx % DriverCatalog.Drivers.Length) + DriverCatalog.Drivers.Length) % DriverCatalog.Drivers.Length;
        cars[0].driverIndex = driverIndex;
        PlayerPrefs.SetInt("cr.driver", driverIndex);
        PlayerPrefs.Save();
        if (showroom) showroom.UpdateDriverLook(DriverCatalog.Get(driverIndex), driverIndex);
        RefreshGarageLabels();
        Signal(click);
    }

    public void SelectTrack(int idx) {
        trackIndex = ((idx % TrackCatalog.Tracks.Length) + TrackCatalog.Tracks.Length) % TrackCatalog.Tracks.Length;
        PlayerPrefs.SetInt("cr.track", trackIndex);
        PlayerPrefs.Save();
        ApplySelectedTrack(true);
        ResetGrid();
        UpdateGates();
        RefreshGarageLabels();
        Signal(click);
    }

    void ApplySelectedTrack(bool rebuildGeometry) {
        var spec = TrackCatalog.Get(trackIndex);
        route = spec.ControlPoints == null
            ? defaultRoute
            : TrackCatalog.SampleClosedCatmullRom(spec.ControlPoints, spec.NodeCount);
        if (rebuildGeometry) {
            TrackCatalog.ApplyRuntimeGeometry(route, this, trackIndex);
            cars[0].InstallGuardrails(true);
        }
    }

    public void SelectCarModel(int idx) {
        if (garageNoticeText) garageNoticeText.text = "";
        modelIndex = ((idx % CarCatalog.Specs.Length) + CarCatalog.Specs.Length) % CarCatalog.Specs.Length;
        LoadSetup(false);
        PlayerPrefs.SetInt("cr.model", modelIndex);
        PlayerPrefs.Save();
        ApplyGarageModelsAndPaints();
    }

    void ChangeCarModel() => SelectCarModel(modelIndex + 1);

    string SetupKey(string part) => "cr.garage." + CarCatalog.Get(modelIndex).AssetPrefix + "." + part;

    void LoadSetup(bool importLegacy) {
        int Read(string part, string legacyKey, int maximum) {
            int fallback = importLegacy && legacyKey != null ? PlayerPrefs.GetInt(legacyKey, 0) : 0;
            return Mathf.Clamp(PlayerPrefs.GetInt(SetupKey(part), fallback), 0, maximum);
        }
        var car = cars[0];
        car.upgrade = Read("engine", "cr.upgrade", 2);
        car.tireUpgrade = Read("tires", null, 2);
        car.brakeUpgrade = Read("brakes", null, 2);
        car.SetSuspensionMode(Read("suspension", "cr.susp", 2));
        colorIndex = Read("paint", "cr.paint", Palette.CarPaints.Length);
    }

    void SaveSetup() {
        var car = cars[0];
        PlayerPrefs.SetInt(SetupKey("engine"), car.upgrade);
        PlayerPrefs.SetInt(SetupKey("tires"), car.tireUpgrade);
        PlayerPrefs.SetInt(SetupKey("brakes"), car.brakeUpgrade);
        PlayerPrefs.SetInt(SetupKey("suspension"), car.suspensionMode);
        PlayerPrefs.SetInt(SetupKey("paint"), colorIndex);
        PlayerPrefs.Save();
    }

    void ApplyPaint() {
        var spec = CarCatalog.Get(modelIndex);
        Color target = colorIndex == 0
            ? spec.FactoryPaint
            : Palette.CarPaints[(colorIndex - 1) % Palette.CarPaints.Length];
        cars[0].SetPaint(target);
        RefreshGarageLabels();
    }

    void ChangePaint(int delta) {
        colorIndex = (colorIndex + delta + Palette.CarPaints.Length + 1) % (Palette.CarPaints.Length + 1);
        ApplyPaint();
        SaveSetup();
    }

    void ChangeUpgrade(int delta) {
        int before = cars[0].upgrade;
        cars[0].upgrade = EquipUpgrade("engine", cars[0].upgrade, delta);
        SaveSetup();
        if (showroom) showroom.ApplyUpgradeVisuals(cars[0]);
        if (cars[0].upgrade != before) PlayUpgradeSound(cars[0].upgrade);
        else Signal(click);
        RefreshGarageLabels();
    }

    public void CycleSuspension() {
        cars[0].SetSuspensionMode((cars[0].suspensionMode + 1) % 3);
        SaveSetup();
        PlayUpgradeSound(cars[0].suspensionMode);
        RefreshGarageLabels();
    }

    void ChangeSuspension(int delta) {
        cars[0].SetSuspensionMode((cars[0].suspensionMode + delta + 3) % 3);
        SaveSetup();
        PlayUpgradeSound(cars[0].suspensionMode);
        RefreshGarageLabels();
    }

    void ChangeTires(int delta) {
        int before = cars[0].tireUpgrade;
        cars[0].tireUpgrade = EquipUpgrade("tires", cars[0].tireUpgrade, delta);
        SaveSetup();
        if (cars[0].tireUpgrade != before) PlayUpgradeSound(cars[0].tireUpgrade);
        else Signal(click);
        RefreshGarageLabels();
    }

    void ChangeBrakes(int delta) {
        int before = cars[0].brakeUpgrade;
        cars[0].brakeUpgrade = EquipUpgrade("brakes", cars[0].brakeUpgrade, delta);
        SaveSetup();
        if (cars[0].brakeUpgrade != before) PlayUpgradeSound(cars[0].brakeUpgrade);
        else Signal(click);
        RefreshGarageLabels();
    }

    void PlayUpgradeSound(int stage) {
        if (upgradeClips != null && upgradeClips.Length > 0)
            Signal(upgradeClips[Mathf.Clamp(stage, 0, upgradeClips.Length - 1)]);
        else
            Signal(bankClip);
    }

    int UnlockedLevel(string part, int equipped) {
        return Mathf.Clamp(Mathf.Max(equipped, PlayerPrefs.GetInt(SetupKey("unlocked." + part), 0)), 0, 2);
    }

    static int UpgradeCost(int level) => level == 1 ? 1000 : 2000;

    int EquipUpgrade(string part, int current, int delta) {
        int target = Mathf.Clamp(current + delta, 0, 2);
        int unlocked = UnlockedLevel(part, current);
        if (unlocked > PlayerPrefs.GetInt(SetupKey("unlocked." + part), 0))
            PlayerPrefs.SetInt(SetupKey("unlocked." + part), unlocked);
        if (target > unlocked) {
            int cost = UpgradeCost(target);
            if (experience < cost) {
                if (garageNoticeText) garageNoticeText.text = $"CẦN {cost:N0} EXP ĐỂ MỞ CẤP {target}";
                return current;
            }
            experience -= cost;
            PlayerPrefs.SetInt(ExperienceKey, experience);
            PlayerPrefs.SetInt(SetupKey("unlocked." + part), target);
            if (garageNoticeText) garageNoticeText.text = $"ĐÃ MỞ CẤP {target}  •  -{cost:N0} EXP";
        } else if (garageNoticeText) {
            garageNoticeText.text = target == current ? "" : "ĐÃ LẮP CẤP ĐÃ MỞ KHÓA";
        }
        return target;
    }

    string NextUpgrade(string part, int current) {
        if (current >= 2) return "TỐI ĐA";
        int next = current + 1;
        return next <= UnlockedLevel(part, current) ? "CẤP TIẾP ĐÃ MỞ" : $"CẤP TIẾP  {UpgradeCost(next):N0} EXP";
    }

    void CycleAudioVolume() {
        AudioGain = AudioGain < 0.2f ? 0.65f : AudioGain < 0.8f ? 1f : 0f;
        PlayerPrefs.SetFloat("cr.volume", AudioGain);
        PlayerPrefs.Save();
        RefreshGarageLabels();
    }

    void RefreshGarageLabels() {
        var spec = CarCatalog.Get(modelIndex);
        var kit = CarCatalog.GetUpgrade(modelIndex, cars[0].upgrade);
        var drv = DriverCatalog.Get(driverIndex);
        var trk = TrackCatalog.Get(trackIndex);
        if (driverTitleText) driverTitleText.text = $"TAY ĐUA: {drv.DisplayName}  •  {drv.PerkSummary}";
        if (driverDetailText) driverDetailText.text = $"{spec.DisplayName}  •  {trk.DisplayName}";
        if (trackTitleText) trackTitleText.text = trk.DisplayName;
        if (trackDetailText) trackDetailText.text = $"{trk.BiomeTag}\n{trk.Summary}";
        if (garageDriverText) garageDriverText.text = $"{drv.DisplayName}  •  {drv.PerkSummary}";

        Color cardSelected = new Color(0.09f, 0.30f, 0.32f, 0.98f);
        if (driverCardBgs != null)
            for (int i = 0; i < driverCardBgs.Length; i++)
                if (driverCardBgs[i]) driverCardBgs[i].color = i == driverIndex ? cardSelected : Palette.PanelMuted;
        if (trackCardBgs != null)
            for (int i = 0; i < trackCardBgs.Length; i++)
                if (trackCardBgs[i]) trackCardBgs[i].color = i == trackIndex ? cardSelected : Palette.PanelMuted;

        if (carModelText) carModelText.text = spec.DisplayName;
        var car = cars[0];
        if (experienceText) experienceText.text = $"{experience:N0} EXP";
        if (carSpecText) carSpecText.text = $"{car.TunedPower:0} HP        {car.TunedTopSpeed:0} KM/H        {spec.MaxRpm:N0} RPM\n{spec.EngineSummary}";
        if (paintText) paintText.text = colorIndex == 0
            ? "MÀU SƠN: ZIN HÃNG"
            : $"MÀU SƠN: {Palette.CarPaintNames[(colorIndex - 1) % Palette.CarPaintNames.Length]}";
        if (bestText) bestText.text = car.upgrade == 0 ? "ZIN" : $"CẤP {car.upgrade} / 2";
        if (engineDetailText) engineDetailText.text = $"{kit.StageName} · {kit.PartSummary}\n{NextUpgrade("engine", car.upgrade)}";
        if (tireButtonText) tireButtonText.text = car.tireUpgrade == 0 ? "ZIN" : $"CẤP {car.tireUpgrade} / 2";
        if (tireDetailText) tireDetailText.text = $"Độ bám ngang +{car.tireUpgrade * spec.StageTireGain:P0}    •    {NextUpgrade("tires", car.tireUpgrade)}";
        if (brakeButtonText) brakeButtonText.text = car.brakeUpgrade == 0 ? "ZIN" : $"CẤP {car.brakeUpgrade} / 2";
        if (brakeDetailText) brakeDetailText.text = $"Lực phanh +{car.brakeUpgrade * spec.StageBrakeGain:P0}    •    {NextUpgrade("brakes", car.brakeUpgrade)}";
        if (suspensionText) suspensionText.text = $"{SuspName(cars[0].suspensionMode)}";
        if (suspensionDetailText) suspensionDetailText.text = car.suspensionMode == 0 ? "TRACK  •  Cứng hơn, ưu tiên độ bám"
            : car.suspensionMode == 1 ? "SPORT  •  Mềm hơn, cân bằng"
            : "DRIFT  •  Giảm độ bám khi trượt";
        if (volumeText) volumeText.text = AudioGain < 0.05f ? "ÂM LƯỢNG: TẮT" : $"ÂM LƯỢNG: {Mathf.RoundToInt(AudioGain * 100f)}%";
    }

    void UpdateGates() {
        bool show = mode != Mode.FreeDrive;
        for (int i = 0; i < gates.Length; i++) {
            bool active = show && i == (progress[0] + 1) % gates.Length;
            foreach (var r in gates[i].GetComponentsInChildren<Renderer>()) {
                r.enabled = show;
                r.sharedMaterial = active ? gateActive : gateIdle;
            }
        }
    }

    void SetPanels() {
        bool inSub = IsGarageOpen || IsCharacterTabOpen || IsTrackTabOpen;
        if (state == State.Title)
            for (int i = 1; i < cars.Length; i++)
                cars[i].gameObject.SetActive(!IsGarageOpen && !IsCharacterTabOpen && mode == Mode.Race);
        title.SetActive(state == State.Title && !inSub);
        hud.SetActive(state == State.Countdown || state == State.Driving || state == State.Paused);
        if (pauseButton) pauseButton.SetActive(state == State.Countdown || state == State.Driving);
        pause.SetActive(state == State.Paused);
        result.SetActive(state == State.Finished);
        if (state != State.Countdown) messageText.text = "";

        var es = EventSystem.current;
        if (es) {
            GameObject target = IsGarageOpen ? settingsDefaultBtn
                : IsCharacterTabOpen ? charDefaultBtn
                : IsTrackTabOpen ? trackDefaultBtn
                : state == State.Title ? titleDefaultBtn
                : state == State.Paused ? pauseDefaultBtn
                : state == State.Finished ? resultDefaultBtn
                : null;
            if (target && target.activeInHierarchy) es.SetSelectedGameObject(target);
        }
    }

    public static string FormatTime(float t) => $"{(int)t / 60:00}:{(int)t % 60:00}.{(int)(t * 100) % 100:00}";

    void BuildUI() {
        var root = new GameObject("Coastal UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.matchWidthOrHeight = 0.5f;
        if (!FindFirstObjectByType<EventSystem>())
            new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));

        title = Panel(root.transform, "Title", new Vector2(0, 0), new Vector2(550, 900), new Vector2(0, 0.5f), Palette.Ink);
        Text(title.transform, "CÂU LẠC BỘ XE / VEN BIỂN", 21, new Vector2(46, 828), new Vector2(470, 34), Palette.Accent);
        Text(title.transform, "BỨT TỐC VEN BIỂN", 46, new Vector2(46, 744), new Vector2(470, 74), Palette.Light, FontStyles.Bold);
        driverTitleText = Text(title.transform, "", 16, new Vector2(46, 700), new Vector2(470, 26), Palette.Gold, FontStyles.Bold);
        driverDetailText = Text(title.transform, "", 14, new Vector2(46, 672), new Vector2(470, 24), Palette.SubtleText);

        titleDefaultBtn = Button(title.transform, "BẮT ĐẦU ĐUA", new Vector2(46, 588), () => Begin(0), true);
        titlePromptRect = titleDefaultBtn.GetComponent<RectTransform>();
        Button(title.transform, "ĐUA TÍNH GIỜ", new Vector2(46, 514), () => Begin(1));
        Button(title.transform, "LÁI TỰ DO", new Vector2(46, 440), () => Begin(2));

        Button(title.transform, "CHỌN NHÂN VẬT", new Vector2(46, 338), OpenCharacterTab, width: 212);
        Button(title.transform, "CHỌN ĐƯỜNG ĐUA", new Vector2(269, 338), OpenTrackTab, width: 212);
        Button(title.transform, "GARA / ĐỘ XE", new Vector2(46, 260), OpenGarage);
        Text(title.transform, "WASD  LÁI XE  •  SPACE  PHANH TAY (DRIFT)\nC  GÓC NHÌN  •  T  PHUỘC  •  R  CỨU XE  •  ESC  TẠM DỪNG", 14, new Vector2(46, 48), new Vector2(475, 72), Palette.SubtleText);

        // Dedicated Character Selection Tab (full 3D sculpted character showcase)
        characterTab = Panel(root.transform, "CharacterTab", new Vector2(0, 0), new Vector2(550, 900), new Vector2(0, 0.5f), Palette.Ink);
        Text(characterTab.transform, "CHỌN NHÂN VẬT", 34, new Vector2(42, 822), new Vector2(465, 50), Palette.Accent, FontStyles.Bold);
        Text(characterTab.transform, "TAY ĐUA & KỸ NĂNG RIÊNG", 16, new Vector2(42, 788), new Vector2(465, 26), Palette.SubtleText);
        driverCardBgs = new UnityEngine.UI.Image[DriverCatalog.Drivers.Length];
        for (int i = 0; i < DriverCatalog.Drivers.Length; i++) {
            int idx = i;
            var d = DriverCatalog.Get(i);
            float yPos = 668f - i * 134f;
            var card = Panel(characterTab.transform, "DriverCard_" + i, new Vector2(42, yPos), new Vector2(466, 114), Vector2.zero, Palette.PanelMuted);
            var btn = card.AddComponent<UnityEngine.UI.Button>();
            btn.onClick.AddListener(() => SelectDriver(idx));
            driverCardBgs[i] = card.GetComponent<UnityEngine.UI.Image>();
            if (i == 0) charDefaultBtn = card;
            var stripe = Panel(card.transform, "SuitSwatch", new Vector2(14, 16), new Vector2(12, 82), Vector2.zero, d.VisorColor);
            stripe.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            Text(card.transform, $"{d.DisplayName}  —  {d.RoleTitle}", 21, new Vector2(40, 62), new Vector2(412, 34), Palette.Light, FontStyles.Bold);
            Text(card.transform, $"Kỹ năng: {d.PerkSummary}", 16, new Vector2(40, 22), new Vector2(412, 30), Palette.Gold);
        }
        Button(characterTab.transform, "XÁC NHẬN & QUAY LẠI", new Vector2(42, 66), CloseSubTabs, true);
        characterTab.SetActive(false);

        // Dedicated Track / Map Selection Tab (live 3D biome & layout preview)
        trackTab = Panel(root.transform, "TrackTab", new Vector2(0, 0), new Vector2(550, 900), new Vector2(0, 0.5f), Palette.Ink);
        Text(trackTab.transform, "CHỌN ĐƯỜNG ĐUA", 34, new Vector2(42, 822), new Vector2(465, 50), Palette.Accent, FontStyles.Bold);
        trackTitleText = Text(trackTab.transform, "", 20, new Vector2(42, 774), new Vector2(465, 30), Palette.Gold, FontStyles.Bold);
        trackDetailText = Text(trackTab.transform, "", 15, new Vector2(42, 722), new Vector2(465, 48), Palette.SubtleText);
        trackCardBgs = new UnityEngine.UI.Image[TrackCatalog.Tracks.Length];
        for (int i = 0; i < TrackCatalog.Tracks.Length; i++) {
            int idx = i;
            var t = TrackCatalog.Get(i);
            float yPos = 556f - i * 150f;
            var card = Panel(trackTab.transform, "TrackCard_" + i, new Vector2(42, yPos), new Vector2(466, 130), Vector2.zero, Palette.PanelMuted);
            var btn = card.AddComponent<UnityEngine.UI.Button>();
            btn.onClick.AddListener(() => SelectTrack(idx));
            trackCardBgs[i] = card.GetComponent<UnityEngine.UI.Image>();
            if (i == 0) trackDefaultBtn = card;
            var swatch = Panel(card.transform, "BiomeSwatch", new Vector2(14, 18), new Vector2(12, 94), Vector2.zero, t.EdgeColor);
            swatch.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            Text(card.transform, t.DisplayName, 21, new Vector2(40, 82), new Vector2(412, 32), Palette.Light, FontStyles.Bold);
            Text(card.transform, t.BiomeTag, 14, new Vector2(40, 56), new Vector2(412, 24), Palette.Gold, FontStyles.Bold);
            Text(card.transform, t.Summary, 14, new Vector2(40, 14), new Vector2(412, 38), Palette.SubtleText);
        }
        Button(trackTab.transform, "ĐUA NGAY", new Vector2(42, 66), () => Begin(0), true, width: 222);
        Button(trackTab.transform, "QUAY LẠI", new Vector2(284, 66), CloseSubTabs, false, width: 222);
        trackTab.SetActive(false);

        hud = new GameObject("HUD", typeof(RectTransform));
        hud.transform.SetParent(root.transform, false);
        var hr = (RectTransform)hud.transform;
        hr.anchorMin = Vector2.zero; hr.anchorMax = Vector2.one; hr.offsetMin = hr.offsetMax = Vector2.zero;

        var mapObject = new GameObject("Minimap", typeof(RectTransform), typeof(RaceMinimap));
        mapObject.transform.SetParent(hud.transform, false);
        var mapRect = (RectTransform)mapObject.transform;
        mapRect.anchorMin = mapRect.anchorMax = mapRect.pivot = Vector2.zero;
        mapRect.anchoredPosition = new Vector2(30, 32);
        mapRect.sizeDelta = new Vector2(230, 230);
        mapObject.GetComponent<RaceMinimap>().race = this;

        var top = Panel(hud.transform, "Race Info", new Vector2(28, -24), new Vector2(510, 86), new Vector2(0, 1), Palette.HudGlass);
        modeText = Text(top.transform, "ĐƯỜNG ĐUA VEN BIỂN", 22, new Vector2(22, 46), new Vector2(470, 32), Palette.Accent, FontStyles.Bold);
        statsText = Text(top.transform, "", 18, new Vector2(22, 12), new Vector2(470, 30), Palette.Light);

        var timer = Panel(hud.transform, "Timer", new Vector2(-104, -24), new Vector2(245, 86), Vector2.one, Palette.HudGlass);
        Text(timer.transform, "THỜI GIAN", 14, new Vector2(20, 54), new Vector2(205, 22), Palette.Accent, FontStyles.Bold);
        timeText = Text(timer.transform, "00:00.00", 34, new Vector2(20, 10), new Vector2(210, 44), Palette.Light, FontStyles.Bold);
        pauseButton = Panel(hud.transform, "PauseButton", new Vector2(-28, -24), new Vector2(64, 64), Vector2.one, Palette.HudGlass);
        var pauseControl = pauseButton.AddComponent<UnityEngine.UI.Button>();
        pauseControl.onClick.AddListener(Pause);
        for (int i = 0; i < 3; i++) {
            var bar = Panel(pauseButton.transform, "Menu line", new Vector2(18, 20 + i * 9), new Vector2(28, 3), Vector2.zero, Palette.Light);
            bar.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        }

        // Top-center Forza-style Drift Score Pill.
        driftPanel = Panel(hud.transform, "Drift Score", new Vector2(0, -24), new Vector2(330, 86), new Vector2(0.5f, 1f), Palette.HudGlass);
        driftPanelRect = driftPanel.GetComponent<RectTransform>();
        driftLabelText = Text(driftPanel.transform, "DRIFT!", 15, new Vector2(0, 56), new Vector2(330, 22), Palette.Accent, FontStyles.Bold);
        driftLabelText.alignment = TextAlignmentOptions.Center;
        driftScoreText = Text(driftPanel.transform, "0", 36, new Vector2(0, 18), new Vector2(330, 44), Palette.Gold, FontStyles.Bold);
        driftScoreText.alignment = TextAlignmentOptions.Center;
        totalDriftText = Text(driftPanel.transform, "TỔNG DRIFT: 0", 13, new Vector2(0, 4), new Vector2(330, 18), Palette.Light);
        totalDriftText.alignment = TextAlignmentOptions.Center;
        driftPanel.SetActive(false);

        var speed = new GameObject("Speed", typeof(RectTransform), typeof(SpeedDial));
        speed.transform.SetParent(hud.transform, false);
        var speedRect = (RectTransform)speed.transform;
        speedRect.anchorMin = speedRect.anchorMax = speedRect.pivot = new Vector2(1, 0);
        speedRect.anchoredPosition = new Vector2(-28, 25);
        speedRect.sizeDelta = new Vector2(232, 232);
        speed.GetComponent<SpeedDial>().car = cars[0];
        hudSpecText = Text(speed.transform, "", 12, new Vector2(36, 42), new Vector2(160, 20), Palette.Light, FontStyles.Bold);
        hudSpecText.alignment = TextAlignmentOptions.Center;
        speedText = Text(speed.transform, "0", 76, new Vector2(23, 92), new Vector2(186, 88), Palette.Light, FontStyles.Italic);
        speedText.alignment = TextAlignmentOptions.Center;
        var unit = Text(speed.transform, "KM/H", 13, new Vector2(62, 72), new Vector2(108, 20), Palette.Light, FontStyles.Bold);
        unit.alignment = TextAlignmentOptions.Center;
        gearText = Text(speed.transform, "1", 27, new Vector2(94, 13), new Vector2(44, 34), Palette.Light, FontStyles.Bold);
        gearText.alignment = TextAlignmentOptions.Center;

        messageText = Text(hud.transform, "", 100, Vector2.zero, new Vector2(650, 170), Palette.Accent, FontStyles.Bold);
        var mr = messageText.rectTransform;
        mr.anchorMin = mr.anchorMax = mr.pivot = new Vector2(0.5f, 0.62f);
        messageText.alignment = TextAlignmentOptions.Center;

        pause = Panel(root.transform, "Pause", Vector2.zero, new Vector2(540, 340), new Vector2(0.5f, 0.5f), Palette.Ink);
        Text(pause.transform, "TẠM DỪNG", 39, new Vector2(52, 248), new Vector2(440, 60), Palette.Accent, FontStyles.Bold);
        pauseDefaultBtn = Button(pause.transform, "TIẾP TỤC", new Vector2(52, 150), Resume, true);
        Button(pause.transform, "QUAY LẠI MENU", new Vector2(52, 65), ReturnTitle);

        result = Panel(root.transform, "Result", Vector2.zero, new Vector2(680, 430), new Vector2(0.5f, 0.5f), Palette.Ink);
        resultPanelRect = result.GetComponent<RectTransform>();
        resultText = Text(result.transform, "", 42, new Vector2(42, 196), new Vector2(610, 208), Palette.Accent, FontStyles.Bold);
        resultDefaultBtn = Button(result.transform, "ĐUA LẠI", new Vector2(42, 125), () => Begin((int)mode), true);
        Button(result.transform, "TRANG CHỦ", new Vector2(42, 48), ReturnTitle);

        settings = Panel(root.transform, "Garage", new Vector2(0, 0), new Vector2(550, 900), new Vector2(0, 0.5f), Palette.Ink);
        Text(settings.transform, "GARA ĐỘ XE", 33, new Vector2(38, 837), new Vector2(450, 48), Palette.Accent, FontStyles.Bold);
        experienceText = Text(settings.transform, "", 20, new Vector2(320, 845), new Vector2(190, 30), Palette.Gold, FontStyles.Bold);
        experienceText.alignment = TextAlignmentOptions.Right;
        carModelText = Text(settings.transform, "", 24, new Vector2(38, 782), new Vector2(470, 40), Palette.Light, FontStyles.Bold);
        carSpecText = Text(settings.transform, "", 16, new Vector2(38, 728), new Vector2(465, 49), Palette.SubtleText);
        Button(settings.transform, "<  XE TRƯỚC", new Vector2(38, 660), () => SelectCarModel(modelIndex-1), width: 212);
        settingsDefaultBtn = Button(settings.transform, "XE SAU  >", new Vector2(265, 660), ChangeCarModel, true, 212);
        Text(settings.transform, "ĐỘNG CƠ & ĐỒ ĐỘ", 18, new Vector2(38, 615), new Vector2(215, 26), Palette.Accent, FontStyles.Bold);
        bestText = Text(settings.transform, "", 18, new Vector2(265, 615), new Vector2(115, 26), Palette.Light, FontStyles.Bold);
        engineDetailText = Text(settings.transform, "", 12, new Vector2(38, 567), new Vector2(342, 46), Palette.SubtleText);
        SmallAdjust(settings.transform, "Động cơ -", new Vector2(385, 602), () => ChangeUpgrade(-1), silentClick: true);
        SmallAdjust(settings.transform, "Động cơ +", new Vector2(435, 602), () => ChangeUpgrade(1), silentClick: true);
        Text(settings.transform, "LỐP", 18, new Vector2(38, 534), new Vector2(200, 26), Palette.Accent, FontStyles.Bold);
        tireButtonText = Text(settings.transform, "", 18, new Vector2(265, 534), new Vector2(115, 26), Palette.Light, FontStyles.Bold);
        tireDetailText = Text(settings.transform, "", 15, new Vector2(38, 507), new Vector2(342, 25), Palette.SubtleText);
        SmallAdjust(settings.transform, "Lốp -", new Vector2(385, 521), () => ChangeTires(-1), silentClick: true);
        SmallAdjust(settings.transform, "Lốp +", new Vector2(435, 521), () => ChangeTires(1), silentClick: true);
        Text(settings.transform, "PHANH", 18, new Vector2(38, 453), new Vector2(200, 26), Palette.Accent, FontStyles.Bold);
        brakeButtonText = Text(settings.transform, "", 18, new Vector2(265, 453), new Vector2(115, 26), Palette.Light, FontStyles.Bold);
        brakeDetailText = Text(settings.transform, "", 15, new Vector2(38, 426), new Vector2(342, 25), Palette.SubtleText);
        SmallAdjust(settings.transform, "Phanh -", new Vector2(385, 440), () => ChangeBrakes(-1), silentClick: true);
        SmallAdjust(settings.transform, "Phanh +", new Vector2(435, 440), () => ChangeBrakes(1), silentClick: true);
        Text(settings.transform, "PHUỘC", 18, new Vector2(38, 372), new Vector2(200, 26), Palette.Accent, FontStyles.Bold);
        suspensionText = Text(settings.transform, "", 18, new Vector2(265, 372), new Vector2(115, 26), Palette.Light, FontStyles.Bold);
        suspensionDetailText = Text(settings.transform, "", 15, new Vector2(38, 345), new Vector2(342, 25), Palette.SubtleText);
        SmallAdjust(settings.transform, "Phuộc -", new Vector2(385, 359), () => ChangeSuspension(-1), silentClick: true);
        SmallAdjust(settings.transform, "Phuộc +", new Vector2(435, 359), () => ChangeSuspension(1), silentClick: true);
        Text(settings.transform, "MÀU SƠN", 18, new Vector2(38, 291), new Vector2(200, 26), Palette.Accent, FontStyles.Bold);
        paintText = Text(settings.transform, "", 15, new Vector2(38, 264), new Vector2(340, 25), Palette.SubtleText);
        SmallAdjust(settings.transform, "Sơn -", new Vector2(385, 278), () => ChangePaint(-1));
        SmallAdjust(settings.transform, "Sơn +", new Vector2(435, 278), () => ChangePaint(1));
        Text(settings.transform, "NHÂN VẬT", 18, new Vector2(38, 224), new Vector2(180, 26), Palette.Gold, FontStyles.Bold);
        garageDriverText = Text(settings.transform, "", 15, new Vector2(38, 198), new Vector2(340, 25), Palette.Light);
        SmallAdjust(settings.transform, "Driver -", new Vector2(385, 208), () => SelectDriver(driverIndex - 1));
        SmallAdjust(settings.transform, "Driver +", new Vector2(435, 208), () => SelectDriver(driverIndex + 1));
        Button(settings.transform, "ÂM LƯỢNG", new Vector2(38, 118), CycleAudioVolume, width: 212);
        volumeText = Text(settings.transform, "", 15, new Vector2(38, 88), new Vector2(220, 25), Palette.SubtleText);
        Button(settings.transform, "QUAY LẠI", new Vector2(265, 118), CloseGarage, width: 212);
        garageNoticeText = Text(settings.transform, "", 15, new Vector2(38, 48), new Vector2(445, 25), Palette.Gold, FontStyles.Bold);
        settings.SetActive(false);
        RefreshGarageLabels();

        var fadeObj = Panel(root.transform, "FadeOverlay", Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f), new Color(Palette.ScreenFade.r, Palette.ScreenFade.g, Palette.ScreenFade.b, 0f));
        var fr = (RectTransform)fadeObj.transform;
        fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = fr.offsetMax = Vector2.zero;
        fadeOverlay = fadeObj.GetComponent<UnityEngine.UI.Image>();
        fadeOverlay.raycastTarget = false;
    }

    GameObject Panel(Transform parent, string name, Vector2 pos, Vector2 size, Vector2 anchor, Color color) {
        var o = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
        o.transform.SetParent(parent, false);
        var r = (RectTransform)o.transform;
        r.anchorMin = r.anchorMax = r.pivot = anchor;
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        o.GetComponent<UnityEngine.UI.Image>().color = color;
        return o;
    }

    void SmallAdjust(Transform parent, string name, Vector2 pos, UnityEngine.Events.UnityAction action, bool silentClick = false) {
        var item = Panel(parent, name, pos, new Vector2(42, 42), Vector2.zero, Palette.PanelMuted);
        var button = item.AddComponent<UnityEngine.UI.Button>();
        button.onClick.AddListener(() => { if (!silentClick) Signal(click); action(); });
        var label = Text(item.transform, name.EndsWith("+") ? "+" : "−", 25, new Vector2(0, 6), new Vector2(42, 32), Palette.Light, FontStyles.Bold);
        label.alignment = TextAlignmentOptions.Center;
    }

    TMP_Text Text(Transform parent, string value, int size, Vector2 pos, Vector2 dimensions, Color color, FontStyles style = FontStyles.Normal) {
        var o = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        o.transform.SetParent(parent, false);
        var t = o.GetComponent<TextMeshProUGUI>();
        var r = t.rectTransform;
        r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
        r.anchoredPosition = pos;
        r.sizeDelta = dimensions;
        t.font = font;
        t.text = value;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = style;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.raycastTarget = false;
        t.outlineColor = Palette.OutlineShadow;
        t.outlineWidth = 0.12f;
        return t;
    }

    GameObject Button(Transform parent, string text, Vector2 pos, UnityEngine.Events.UnityAction action, bool primary = false, float width = 435f) {
        var o = Panel(parent, text, pos, new Vector2(width, 61), Vector2.zero, primary ? Palette.Accent : Palette.PanelMuted);
        var b = o.AddComponent<UnityEngine.UI.Button>();
        var c = b.colors;
        c.highlightedColor = Palette.AccentHighlight;
        c.pressedColor = Palette.AccentPressed;
        c.selectedColor = Palette.AccentHighlight;
        c.fadeDuration = 0.14f;
        b.colors = c;
        b.onClick.AddListener(() => { Signal(click); action(); });
        Text(o.transform, text, width < 220f ? 17 : 22, new Vector2(18, 14), new Vector2(width-26f, 34), primary ? Palette.Ink : Palette.Light, FontStyles.Bold);
        return o;
    }

    void OnDestroy() {
        PausedGlobal = false;
        Time.timeScale = 1f;
        if (click) Destroy(click);
        if (checkpoint) Destroy(checkpoint);
        if (bankClip) Destroy(bankClip);
        if (finishWinClip) Destroy(finishWinClip);
        if (finishLoseClip) Destroy(finishLoseClip);
        if (ambientClip) Destroy(ambientClip);
        if (countdownClip) Destroy(countdownClip);
        if (upgradeClips != null)
            for (int i = 0; i < upgradeClips.Length; i++)
                if (upgradeClips[i]) Destroy(upgradeClips[i]);
    }
}
}
