namespace SpellBrigadeLootBeams;

using BepInEx.Configuration;

/// <summary>BepInEx/config/com.stefanws0.spellbrigadelootbeams.cfg</summary>
internal static class ModConfig
{
    public static ConfigEntry<bool> Enabled = null!;
    public static ConfigEntry<bool> ShowHealth = null!;
    public static ConfigEntry<bool> ShowMagnet = null!;
    public static ConfigEntry<bool> ShowArtifact = null!;
    public static ConfigEntry<string> HealthColor = null!;
    public static ConfigEntry<string> MagnetColor = null!;
    public static ConfigEntry<string> ArtifactColor = null!;
    public static ConfigEntry<float> Height = null!;
    public static ConfigEntry<float> Width = null!;
    public static ConfigEntry<float> Opacity = null!;
    public static ConfigEntry<float> FadeDistance = null!;
    public static ConfigEntry<float> PulseSpeed = null!;
    public static ConfigEntry<float> PulseAmount = null!;
    public static ConfigEntry<float> ScanInterval = null!;
    public static ConfigEntry<bool> LogPickups = null!;
    public static ConfigEntry<bool> TestHotkeys = null!;

    public static void Init(ConfigFile cfg)
    {
        Enabled = cfg.Bind("General", "Enabled", true,
            "Show a beam of light above potions and power-ups lying on the ground. Can be switched off while playing.");

        ShowHealth = cfg.Bind("Pickups", "Health", true, "Beam above Health Potions.");
        ShowMagnet = cfg.Bind("Pickups", "Magnet", true, "Beam above Magnets.");
        ShowArtifact = cfg.Bind("Pickups", "Artifact", true, "Beam above Artifacts.");

        HealthColor = cfg.Bind("Colors", "Health", "#FF3B4E", "Beam colour for Health Potions, as #RRGGBB or #RRGGBBAA.");
        MagnetColor = cfg.Bind("Colors", "Magnet", "#3FA9FF", "Beam colour for Magnets, as #RRGGBB or #RRGGBBAA.");
        ArtifactColor = cfg.Bind("Colors", "Artifact", "#FFC93C", "Beam colour for Artifacts, as #RRGGBB or #RRGGBBAA.");

        Height = cfg.Bind("Beam", "Height", 6f,
            new ConfigDescription("How tall the beam is, in world units.", new AcceptableValueRange<float>(1f, 30f)));
        Width = cfg.Bind("Beam", "Width", 0.9f,
            new ConfigDescription("How wide the beam's glow is, in world units.", new AcceptableValueRange<float>(0.1f, 5f)));
        Opacity = cfg.Bind("Beam", "Opacity", 0.85f,
            new ConfigDescription("How solid the beam is at its brightest (0 = invisible, 1 = fully solid).",
                new AcceptableValueRange<float>(0.05f, 1f)));
        FadeDistance = cfg.Bind("Beam", "FadeDistance", 3f,
            new ConfigDescription("The beam starts fading when your wizard comes this close (world units) and is gone just before you " +
                                  "reach the item. 0 = never fade.", new AcceptableValueRange<float>(0f, 20f)));
        PulseSpeed = cfg.Bind("Beam", "PulseSpeed", 0.6f,
            new ConfigDescription("Pulses per second. 0 = no pulse.", new AcceptableValueRange<float>(0f, 5f)));
        PulseAmount = cfg.Bind("Beam", "PulseAmount", 0.3f,
            new ConfigDescription("How much the beam dims during a pulse (0 = steady, 1 = fades out completely).",
                new AcceptableValueRange<float>(0f, 1f)));

        ScanInterval = cfg.Bind("General", "ScanInterval", 0.25f,
            new ConfigDescription("Seconds between looking for new pickups.", new AcceptableValueRange<float>(0.05f, 2f)));
        LogPickups = cfg.Bind("Debug", "LogPickups", false,
            "Write one line per pickup the first time it is seen: its kind, object name and position.");
        TestHotkeys = cfg.Bind("Debug", "TestHotkeys", false,
            "For testing, as host inside a run: Ctrl+L drops a Health Potion next to your wizard.");
    }
}
