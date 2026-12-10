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
    private const string KeySkillEffects = "gfx_fx";
    private const string KeyHideOtherPlayers = "gfx_hide_other";
    private const string KeyFpsCap = "gfx_fps_cap";

    private static bool loaded;

    public static bool SecondaryBackground { get; private set; } = true;
    public static bool SkillEffects { get; private set; } = true;
    public static bool HideOtherPlayers { get; private set; } = false;
    public static bool FpsCap { get; private set; } = false;

    public static bool ShouldPaintSecondaryBackground
        => SecondaryBackground && Mod.CuongLe.DoHoa.HienThiBackground && !GameCanvas.lowGraphic;

    public static bool ShouldPaintSkillEffects
        => SkillEffects && !GameCanvas.lowGraphic;

    public static GraphicsPreset? CurrentPreset
    {
        get
        {
            if (SecondaryBackground && SkillEffects && !HideOtherPlayers && !FpsCap)
                return GraphicsPreset.High;
            if (!SecondaryBackground && SkillEffects && !HideOtherPlayers && !FpsCap)
                return GraphicsPreset.Medium;
            if (!SecondaryBackground && !SkillEffects && HideOtherPlayers && FpsCap)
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

        if (Rms.loadRMSInt(KeyInitialized) == 1)
        {
            SecondaryBackground = Rms.loadRMSInt(KeySecondaryBg) != 0;
            SkillEffects = Rms.loadRMSInt(KeySkillEffects) != 0;
            HideOtherPlayers = Rms.loadRMSInt(KeyHideOtherPlayers) == 1;
            FpsCap = Rms.loadRMSInt(KeyFpsCap) == 1;
        }
        else
        {
            ApplyPresetValues(DetectDefaultPreset());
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
        ApplyPresetValues(preset);
        Mod.CuongLe.DoHoa.HienThiBackground = SecondaryBackground;
        Rms.saveRMSInt("saveBackground", SecondaryBackground ? 1 : 0);
        Save();
        Main.ApplyTargetFrameRate();
    }

    public static void ToggleSecondaryBackground()
    {
        loaded = true;
        SecondaryBackground = !SecondaryBackground;
        Mod.CuongLe.DoHoa.HienThiBackground = SecondaryBackground;
        Rms.saveRMSInt("saveBackground", SecondaryBackground ? 1 : 0);
        Save();
    }

    public static void ToggleSkillEffects()
    {
        loaded = true;
        SkillEffects = !SkillEffects;
        Save();
    }

    public static void ToggleHideOtherPlayers()
    {
        loaded = true;
        HideOtherPlayers = !HideOtherPlayers;
        Save();
    }

    public static void ToggleFpsCap()
    {
        loaded = true;
        FpsCap = !FpsCap;
        Save();
        Main.ApplyTargetFrameRate();
    }

    public static bool ShouldHideOtherChar(Char ch)
    {
        if (!HideOtherPlayers || ch == null || ch.me)
            return false;

        Char me = Char.myCharz();
        if (me != null)
        {
            if (ReferenceEquals(ch, me) || ch.charID == me.charID)
                return false;
            if (ch.charID == -me.charID)
                return false;
            if (ReferenceEquals(ch, me.charFocus))
                return false;
            if (ch.cTypePk == 3 || ch.cTypePk == 5
                || (me.cFlag != 0 && ch.cFlag != 0
                    && (me.cFlag == 8 || ch.cFlag == 8 || me.cFlag != ch.cFlag)))
                return false;
        }

        if (ch.cName == "Trọng tài")
            return false;

        bool isDiscipleOrMini = ch.isPet || ch.isMiniPet
            || (ch.cName != null && (ch.cName.StartsWith("$") || ch.cName.StartsWith("#")));
        if (ch.charID < 0 && !isDiscipleOrMini)
            return false;

        return true;
    }

    public static bool ShouldHideOtherPet(Char owner)
        => HideOtherPlayers && owner != null && !owner.me && !ReferenceEquals(owner, Char.myCharz());

    private static void ApplyPresetValues(GraphicsPreset preset)
    {
        switch (preset)
        {
            case GraphicsPreset.High:
                SecondaryBackground = true;
                SkillEffects = true;
                HideOtherPlayers = false;
                FpsCap = false;
                break;
            case GraphicsPreset.Medium:
                SecondaryBackground = false;
                SkillEffects = true;
                HideOtherPlayers = false;
                FpsCap = false;
                break;
            default:
                SecondaryBackground = false;
                SkillEffects = false;
                HideOtherPlayers = true;
                FpsCap = true;
                break;
        }
    }

    private static void Save()
    {
        Rms.saveRMSInt(KeyInitialized, 1);
        Rms.saveRMSInt(KeySecondaryBg, SecondaryBackground ? 1 : 0);
        Rms.saveRMSInt(KeySkillEffects, SkillEffects ? 1 : 0);
        Rms.saveRMSInt(KeyHideOtherPlayers, HideOtherPlayers ? 1 : 0);
        Rms.saveRMSInt(KeyFpsCap, FpsCap ? 1 : 0);
    }
}
