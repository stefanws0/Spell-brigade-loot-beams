namespace SpellBrigadeLootBeams;

using SpellBrigadeLootBeams.Game;
using UnityEngine;

/// <summary>
/// For other mods that drop their own items (Trinkets): call <see cref="Show"/> every frame while an item lies on the
/// ground and it gets a beam like the game's pickups, in the colour given. The beam goes away about half a second after
/// the last call, so nothing has to be removed. Meant to be called through reflection, so neither mod needs the other.
/// </summary>
public static class LootBeamsApi
{
    /// <summary>Bumped when <see cref="Show"/> changes.</summary>
    public const int ApiVersion = 1;

    /// <param name="source">The calling mod, e.g. "Trinkets".</param>
    /// <param name="id">The item's id, unique within the source.</param>
    /// <param name="position">Where the item lies (the beam stands on this point).</param>
    /// <param name="color">The beam colour.</param>
    public static void Show(string source, int id, Vector3 position, Color color)
    {
        if (!ModConfig.Enabled.Value) return;
        PickupWatcher.ShowModded(source, id, position, color, Time.unscaledTime);
    }
}
