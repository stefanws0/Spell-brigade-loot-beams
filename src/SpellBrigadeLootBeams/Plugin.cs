namespace SpellBrigadeLootBeams;

using BepInEx;
using BepInEx.Unity.IL2CPP;
using SpellBrigadeLootBeams.Game;

/// <summary>BepInEx entry point: config and the per-frame runner. No Harmony patches in this mod.</summary>
[BepInPlugin(Guid, Name, Version)]
public class Plugin : BasePlugin
{
    public const string Guid = "com.stefanws0.spellbrigadelootbeams";
    public const string Name = "SpellBrigadeLootBeams";
    public const string Version = "0.2.0";

    public override void Load()
    {
        ModLog.Init(Log);
        ModLog.Step("Load: config");
        ModConfig.Init(Config);
        ModLog.Step("Load: registering LootBeamsRunner");
        AddComponent<LootBeamsRunner>();
        ModLog.Step("Load: done");
        var off = ModConfig.Enabled.Value ? "" : " (General.Enabled is off: no beams are drawn)";
        ModLog.Info($"{Name} {Version} loaded{off}.");
    }
}
