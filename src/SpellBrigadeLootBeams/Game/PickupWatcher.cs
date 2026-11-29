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

    /// <summary>The pickups with a beam right now. Refreshed by <see cref="Update"/>.</summary>
    public static readonly List<TrackedPickup> Tracked = new();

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
        if (now < _nextScan) return;
        _nextScan = now + ModConfig.ScanInterval.Value;
        Scan(now);
    }

    private static void Clear()
    {
        if (ByPtr.Count == 0 && Tracked.Count == 0) return;
        ByPtr.Clear();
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
            Clear();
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
            ByPtr[ptr] = new TrackedPickup { Target = target, Kind = kind, Since = now };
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

        Tracked.Clear();
        foreach (var t in ByPtr.Values) Tracked.Add(t);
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
