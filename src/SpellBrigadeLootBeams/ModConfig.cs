namespace SpellBrigadeLootBeams;

using BepInEx.Configuration;

/// <summary>BepInEx/config/com.stefanws0.spellbrigadelootbeams.cfg</summary>
internal static class ModConfig
{
    public static ConfigEntry<bool> Enabled = null!;
    public static ConfigEntry<bool> ShowHealth = null!;
    public static ConfigEntry<bool> ShowMagnet = null!;
    public static ConfigEntry<bool> ShowArtifact = null!;
    public static ConfigEntry<bool> ShowModded = null!;
    public static ConfigEntry<float> ModdedSize = null!;
    public static ConfigEntry<float> ModdedOpacity = null!;
    public static ConfigEntry<float> ModdedFadeDistance = null!;
    public static ConfigEntry<string> HealthColor = null!;
    public static ConfigEntry<string> MagnetColor = null!;
    public static ConfigEntry<string> ArtifactColor = null!;
    public static ConfigEntry<float> Height = null!;
    public static ConfigEntry<float> Width = null!;
    public static ConfigEntry<float> Opacity = null!;
    public static ConfigEntry<float> FadeDistance = null!;
    public static ConfigEntry<float> PulseSpeed = null!;
    public static ConfigEntry<float> PulseAmount = null!;
    public static ConfigEntry<float> BurstSeconds = null!;
    public static ConfigEntry<float> BurstScale = null!;
    public static ConfigEntry<float> CoreWidth = null!;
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
        ShowModded = cfg.Bind("Pickups", "OtherMods", true, "Beam above items other mods drop (like Trinkets), in their own colour.");
        ModdedSize = cfg.Bind("Pickups", "OtherModsSize", 0.55f, "Width and height of those beams compared to the potion's beam (they can come several at once).");
        ModdedOpacity = cfg.Bind("Pickups", "OtherModsOpacity", 0.75f, "Brightness of those beams compared to the potion's beam.");
        ModdedFadeDistance = cfg.Bind("Pickups", "OtherModsFadeDistance", 6f, "Those beams fade out within this many units of your wizard (they did their job by then).");

        HealthColor = cfg.Bind("Colors", "Health", "#FF3B4E", "Beam colour for Health Potions, as #RRGGBB or #RRGGBBAA.");
        MagnetColor = cfg.Bind("Colors", "Magnet", "#3FA9FF", "Beam colour for Magnets, as #RRGGBB or #RRGGBBAA.");
        ArtifactColor = cfg.Bind("Colors", "Artifact", "#FFC93C", "Beam colour for Artifacts, as #RRGGBB or #RRGGBBAA.");

        Height = cfg.Bind("Beam", "Height", 8f,
            new ConfigDescription("How tall the beam is, in world units.", new AcceptableValueRange<float>(1f, 30f)));
        Width = cfg.Bind("Beam", "Width", 1.4f,
            new ConfigDescription("How wide the beam's glow is, in world units.", new AcceptableValueRange<float>(0.1f, 5f)));
        Opacity = cfg.Bind("Beam", "Opacity", 1f,
            new ConfigDescription("How solid the beam is at its brightest (0 = invisible, 1 = fully solid).",
                new AcceptableValueRange<float>(0.05f, 1f)));
        FadeDistance = cfg.Bind("Beam", "FadeDistance", 3f,
            new ConfigDescription("The beam starts fading when your wizard comes this close (world units) and is gone just before you " +
                                  "reach the item. 0 = never fade.", new AcceptableValueRange<float>(0f, 20f)));
        PulseSpeed = cfg.Bind("Beam", "PulseSpeed", 0.6f,
            new ConfigDescription("Pulses per second. 0 = no pulse.", new AcceptableValueRange<float>(0f, 5f)));
        PulseAmount = cfg.Bind("Beam", "PulseAmount", 0.2f,
            new ConfigDescription("How much the beam dims during a pulse (0 = steady, 1 = fades out completely).",
                new AcceptableValueRange<float>(0f, 1f)));

        CoreWidth = cfg.Bind("Beam", "CoreWidth", 0.35f,
            new ConfigDescription("Width of the bright, near-white core as a share of the beam's width. 0 = no core.",
                new AcceptableValueRange<float>(0f, 1f)));
        BurstSeconds = cfg.Bind("Burst", "Seconds", 1.5f,
            new ConfigDescription("When an item drops, its beam starts bigger and brighter and settles to the normal look over this " +
                                  "many seconds. 0 = no burst.", new AcceptableValueRange<float>(0f, 10f)));
        BurstScale = cfg.Bind("Burst", "Scale", 1.8f,
            new ConfigDescription("How much bigger the beam is the moment the item drops (1 = same size).",
                new AcceptableValueRange<float>(1f, 5f)));

        ScanInterval = cfg.Bind("General", "ScanInterval", 0.25f,
            new ConfigDescription("Seconds between looking for new pickups.", new AcceptableValueRange<float>(0.05f, 2f)));
        LogPickups = cfg.Bind("Debug", "LogPickups", false,
            "Write one line per pickup the first time it is seen: its kind, object name and position.");
        TestHotkeys = cfg.Bind("Debug", "TestHotkeys", false,
            "For testing, as host inside a run: Ctrl+L drops a Health Potion next to your wizard.");
    }
}
