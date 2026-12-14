using UnityEngine;

public enum GraphicsPreset
{
    High = 0,
    Medium = 1,
    Low = 2
}

public static class GraphicsSettings
{
    private const string KeyInitialized = "gfx_init";
    private const string KeySecondaryBg = "gfx_bg";
    private const string KeyLegacyBackground = "saveBackground";
    private const string KeySkillEffects = "gfx_fx";
    private const string KeyFpsCap = "gfx_fps_cap";
    private const string KeyLowGraphic = "lowGraphic";

    private static bool loaded;

    public static bool SecondaryBackground { get; private set; } = true;
    public static bool SkillEffects { get; private set; } = true;
    public static bool FpsCap { get; private set; } = false;
    public static bool PendingLowGraphic { get; private set; } = false;

    public static bool ShouldPaintSecondaryBackground
        => SecondaryBackground && !GameCanvas.lowGraphic;

    public static bool ShouldPaintSkillEffects
        => SkillEffects && !GameCanvas.lowGraphic;

    public static GraphicsPreset? CurrentPreset
    {
        get
        {
            if (!PendingLowGraphic && SecondaryBackground && SkillEffects && !FpsCap)
                return GraphicsPreset.High;
            if (!PendingLowGraphic && !SecondaryBackground && SkillEffects && !FpsCap)
                return GraphicsPreset.Medium;
            if (PendingLowGraphic && !SecondaryBackground && !SkillEffects && FpsCap)
                return GraphicsPreset.Low;
            return null;
        }
    }

    public static string CurrentPresetLabel
    {
        get
        {
            switch (CurrentPreset)
            {
                case GraphicsPreset.High:
                    return "Cao";
                case GraphicsPreset.Medium:
                    return "Trung bình";
                case GraphicsPreset.Low:
                    return "Thấp";
                default:
                    return "Tùy chỉnh";
            }
        }
    }

    public static void Load()
    {
        if (loaded) return;
        loaded = true;

        bool savedLow = Rms.loadRMSInt(KeyLowGraphic) == 1;
        bool legacyBackgroundEnabled = Rms.loadRMSInt(KeyLegacyBackground) != 0;
        if (Rms.loadRMSInt(KeyInitialized) == 1)
        {
            PendingLowGraphic = savedLow;
            SecondaryBackground = Rms.loadRMSInt(KeySecondaryBg) != 0 && legacyBackgroundEnabled;
            SkillEffects = Rms.loadRMSInt(KeySkillEffects) != 0;
            FpsCap = Rms.loadRMSInt(KeyFpsCap) == 1;
        }
        else
        {
            GraphicsPreset initial = savedLow ? GraphicsPreset.Low : DetectDefaultPreset();
            ApplyPresetValues(initial);
            SecondaryBackground = SecondaryBackground && legacyBackgroundEnabled;
            Rms.saveRMSInt(KeyLowGraphic, PendingLowGraphic ? 1 : 0);
            Save();
        }

        Main.ApplyTargetFrameRate();
    }

    public static GraphicsPreset DetectDefaultPreset()
    {
        int ramMb = SystemInfo.systemMemorySize;
        int cores = SystemInfo.processorCount;
        int freqMhz = SystemInfo.processorFrequency;
        int vramMb = SystemInfo.graphicsMemorySize;

        bool mobile = Application.platform == RuntimePlatform.Android
            || Application.platform == RuntimePlatform.IPhonePlayer
            || Hud.HudLayout.IsMobileLayout;

        if (mobile)
        {
            if ((ramMb > 0 && ramMb < 3600) || (cores > 0 && cores <= 4) || (vramMb > 0 && vramMb < 512))
                return GraphicsPreset.Low;
            if (ramMb >= 6500 && cores >= 6 && (freqMhz <= 0 || freqMhz >= 2200))
                return GraphicsPreset.High;
            return GraphicsPreset.Medium;
        }

        if ((ramMb > 0 && ramMb < 4000) || (cores > 0 && cores <= 2))
            return GraphicsPreset.Low;
        if (ramMb >= 7500 && cores >= 4 && (vramMb <= 0 || vramMb >= 1024))
            return GraphicsPreset.High;
        return GraphicsPreset.Medium;
    }

    public static void ApplyPreset(GraphicsPreset preset)
    {
        loaded = true;
        bool targetLow = preset == GraphicsPreset.Low;
        bool restartRequired = targetLow != GameCanvas.lowGraphic;

        ApplyPresetValues(preset);
        Rms.saveRMSInt(KeyLowGraphic, PendingLowGraphic ? 1 : 0);
        Save();
        Main.ApplyTargetFrameRate();

        if (restartRequired)
        {
            GameCanvas.startOK(mResources.plsRestartGame, 8885, null);
        }
    }

    public static void ToggleSecondaryBackground()
    {
        loaded = true;
        SecondaryBackground = !SecondaryBackground;
        Save();
    }

    public static void ToggleSkillEffects()
    {
        loaded = true;
        SkillEffects = !SkillEffects;
        Save();
    }

    public static void ToggleFpsCap()
    {
        loaded = true;
        FpsCap = !FpsCap;
        Save();
        Main.ApplyTargetFrameRate();
    }

    private static void ApplyPresetValues(GraphicsPreset preset)
    {
        switch (preset)
        {
            case GraphicsPreset.High:
                PendingLowGraphic = false;
                SecondaryBackground = true;
                SkillEffects = true;
                FpsCap = false;
                break;
            case GraphicsPreset.Medium:
                PendingLowGraphic = false;
                SecondaryBackground = false;
                SkillEffects = true;
                FpsCap = false;
                break;
            default:
                PendingLowGraphic = true;
                SecondaryBackground = false;
                SkillEffects = false;
                FpsCap = true;
                break;
        }
    }

    private static void Save()
    {
        Rms.saveRMSInt(KeyInitialized, 1);
        Rms.saveRMSInt(KeySecondaryBg, SecondaryBackground ? 1 : 0);
        Rms.saveRMSInt(KeyLegacyBackground, SecondaryBackground ? 1 : 0);
        Rms.saveRMSInt(KeySkillEffects, SkillEffects ? 1 : 0);
        Rms.saveRMSInt(KeyFpsCap, FpsCap ? 1 : 0);
    }
}
