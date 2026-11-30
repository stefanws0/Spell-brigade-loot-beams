namespace SpellBrigadeLootBeams.Core;

/// <summary>The kinds of pickup that get a beam. Each has its own colour setting.</summary>
public enum PickupKind
{
    Health,
    Magnet,
    Artifact,

    /// <summary>An item another mod draws and reports through LootBeamsApi (it brings its own colour).</summary>
    Modded,
}
