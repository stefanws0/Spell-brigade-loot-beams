namespace SpellBrigadeLootBeams.Game;

using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using SpellBrigadeLootBeams.Core;
using UnityEngine;
using UObject = UnityEngine.Object;

/// <summary>One pickup lying on the ground that has a beam.</summary>
internal sealed class TrackedPickup
{
    public Transform Target = null!;
    public PickupKind Kind;

    /// <summary>When the mod first saw this pickup (unscaled time), for the fade-in.</summary>
    public float Since;

    /// <summary>The height it lay at when first seen: a pickup carried well above it (Arcane Row's Collector bird) has no beam.</summary>
    public float GroundY = float.NaN;

    /// <summary>Items from other mods (see <see cref="LootBeamsApi"/>): their own spot and colour, no Transform.</summary>
    public Vector3? Position;
    public Color? Color;
    public float LastShown;
}

/// <summary>
/// Every <see cref="ModConfig.ScanInterval"/> seconds, lists the pickups lying in the level. Source: the game's own
/// screen pointers (<c>ScreenPointerManager.activePointers</c>), which the game registers for every Health Potion,
/// Magnet and Artifact while it lies on the ground and removes once it is picked up. Patch-free: it only reads.
/// </summary>
internal static class PickupWatcher
{
    private const float PlayerLookupSeconds = 1f;

    private static readonly Dictionary<IntPtr, TrackedPickup> ByPtr = new();
    private static readonly HashSet<IntPtr> Seen = new();
    private static readonly List<IntPtr> Gone = new();
    private static float _nextScan;
    private static float _nextPlayerLookup;
    private static GameplayPlayerIdentity? _local;

    /// <summary>The pickups with a beam right now: the game's own plus other mods' items. Refreshed by <see cref="Update"/>.</summary>
    public static readonly List<TrackedPickup> Tracked = new();

    private static readonly List<TrackedPickup> GameItems = new();
    private static readonly Dictionary<(string Source, int Id), TrackedPickup> Modded = new();
    private static readonly List<(string, int)> ModdedGone = new();

    /// <summary>Seconds an item from another mod keeps its beam after the mod last reported it.</summary>
    private const float ModdedTimeout = 0.5f;

    /// <summary>Called through <see cref="LootBeamsApi.Show"/>.</summary>
    public static void ShowModded(string source, int id, Vector3 position, Color color, float now)
    {
        if (!Modded.TryGetValue((source, id), out var t))
        {
            t = new TrackedPickup { Kind = PickupKind.Modded, Since = now };
            Modded[(source, id)] = t;
            if (ModConfig.LogPickups.Value) ModLog.Info($"Pickup from {source} #{id} at ({position.x:0.#}, {position.y:0.#}, {position.z:0.#}).");
        }

        t.Position = position;
        t.Color = color;
        t.LastShown = now;
    }

    /// <summary>Where the local wizard stands, or null (lobby, menus, between levels).</summary>
    public static Vector3? PlayerPosition { get; private set; }

    /// <summary>Called every frame by <see cref="LootBeamsRunner"/>.</summary>
    public static void Update(float now)
    {
        if (!ModConfig.Enabled.Value)
        {
            Clear();
            return;
        }

        UpdatePlayer(now);
        if (now >= _nextScan)
        {
            _nextScan = now + ModConfig.ScanInterval.Value;
            Scan(now);
        }

        ModdedGone.Clear();
        foreach (var kv in Modded)
            if (now - kv.Value.LastShown > ModdedTimeout) ModdedGone.Add(kv.Key);
        foreach (var k in ModdedGone) Modded.Remove(k);

        Tracked.Clear();
        Tracked.AddRange(GameItems);
        if (ModConfig.ShowModded.Value)
            foreach (var t in Modded.Values) Tracked.Add(t);
    }

    private static void Clear()
    {
        ByPtr.Clear();
        GameItems.Clear();
        Modded.Clear();
        Tracked.Clear();
    }

    private static void UpdatePlayer(float now)
    {
        try
        {
            if ((_local == null || !_local.IsOwner) && now >= _nextPlayerLookup)
            {
                _nextPlayerLookup = now + PlayerLookupSeconds;
                _local = LocalIdentity();
            }

            var body = _local != null ? _local.currentGameplayPlayer : null;
            PlayerPosition = body != null ? body.transform.position : null;
        }
        catch (Exception ex)
        {
            _local = null;
            PlayerPosition = null;
            ModLog.WarnOnce("player", $"Could not find your wizard; beams will not fade up close. {ex.Message}");
        }
    }

    private static GameplayPlayerIdentity? LocalIdentity()
    {
        ModLog.StepOnce("identity", "PickupWatcher: first GameplayPlayerIdentity lookup");
        // The game's own list of wizards first: reading it costs nothing, while a search walks every loaded object.
        try
        {
            var mgr = GameplayPlayerManager.Instance;
            var listed = mgr != null ? mgr.Identities : null;
            if (listed != null)
            {
                for (int i = 0; i < listed.Count; i++)
                {
                    var identity = listed[i];
                    if (identity != null && identity.IsOwner) return identity;
                }

                return null;
            }
        }
        catch
        {
            // fall through to the search
        }

        var found = UObject.FindObjectsOfType(Il2CppType.Of<GameplayPlayerIdentity>());
        if (found == null) return null;
        foreach (var obj in found)
        {
            var identity = obj?.TryCast<GameplayPlayerIdentity>();
            if (identity != null && identity.IsOwner) return identity;
        }

        return null;
    }

    private static void Scan(float now)
    {
        ModLog.StepOnce("pointers", "PickupWatcher: first ScreenPointerManager read");
        var spm = ScreenPointerManager.Instance;
        var pointers = spm != null ? spm.activePointers : null;
        if (pointers == null)
        {
            ByPtr.Clear();
            GameItems.Clear();
            return;
        }

        Seen.Clear();
        foreach (var kv in pointers)
        {
            var target = kv.Key;
            var sp = kv.Value;
            if (target == null || sp == null) continue;
            if (!TryKind(sp.pointerType, out var kind) || !Wanted(kind)) continue;
            if (!target.gameObject.activeInHierarchy) continue;

            var ptr = target.Pointer;
            Seen.Add(ptr);
            if (ByPtr.ContainsKey(ptr)) continue;
            ByPtr[ptr] = new TrackedPickup { Target = target, Kind = kind, Since = now, GroundY = target.position.y };
            if (ModConfig.LogPickups.Value)
            {
                var p = target.position;
                ModLog.Info($"Pickup {kind}: '{target.name}' at ({p.x:0.#}, {p.y:0.#}, {p.z:0.#}).");
            }
        }

        Gone.Clear();
        foreach (var ptr in ByPtr.Keys)
        {
            if (!Seen.Contains(ptr)) Gone.Add(ptr);
        }

        for (int i = 0; i < Gone.Count; i++) ByPtr.Remove(Gone[i]);

        GameItems.Clear();
        foreach (var t in ByPtr.Values) GameItems.Add(t);
    }

    // global:: because UnityEngine has its own PointerType (a UI enum), which wins over the game's inside this namespace.
    private static bool TryKind(global::PointerType type, out PickupKind kind)
    {
        switch (type)
        {
            case global::PointerType.HealthPickup:
                kind = PickupKind.Health;
                return true;
            case global::PointerType.MagnetPickup:
                kind = PickupKind.Magnet;
                return true;
            case global::PointerType.ArtifactPickup:
                kind = PickupKind.Artifact;
                return true;
            default:
                kind = PickupKind.Health;
                return false;
        }
    }

    private static bool Wanted(PickupKind kind) => kind switch
    {
        PickupKind.Health => ModConfig.ShowHealth.Value,
        PickupKind.Magnet => ModConfig.ShowMagnet.Value,
        PickupKind.Artifact => ModConfig.ShowArtifact.Value,
        _ => false,
    };
}
