namespace SpellBrigadeLootBeams.Game;

using UnityEngine.InputSystem;

/// <summary>
/// Test hotkey (config <c>Debug.TestHotkeys</c>), read every frame: Ctrl+L drops a Health Potion 3 units next to
/// the wizard through the game's own <c>PickupSpawner.SpawnPickup</c>. Host only, and only inside a run.
/// </summary>
internal static class TestHotkeys
{
    private static bool _keyboardRead;

    public static void Update()
    {
        if (!ModConfig.TestHotkeys.Value) return;
        var first = !_keyboardRead;
        _keyboardRead = true; // before the read, so a throwing read can't write this breadcrumb every frame
        if (first) ModLog.Step("first Keyboard.current read");
        var keyboard = Keyboard.current;
        if (first) ModLog.Step("first Keyboard.current read done");
        if (keyboard == null) return;
        if (!keyboard.leftCtrlKey.isPressed && !keyboard.rightCtrlKey.isPressed) return;
        if (keyboard.lKey.wasPressedThisFrame) SpawnPotion();
    }

    private static void SpawnPotion()
    {
        var player = PickupWatcher.PlayerPosition;
        if (!player.HasValue)
        {
            ModLog.Info("Ctrl+L: only works in a mission, while your wizard is up.");
            return;
        }

        var spawner = NetworkSingleton<PickupSpawner>.Instance;
        if (spawner == null || !spawner.IsServer)
        {
            ModLog.Info("Ctrl+L: only works when you host (or play solo).");
            return;
        }

        var position = player.Value + new UnityEngine.Vector3(3f, 0f, 0f);
        ModLog.Step("Ctrl+L: PickupSpawner.SpawnPickup");
        spawner.SpawnPickup(position, UnityEngine.Quaternion.identity, spawner.HealthPickupPrefab);
        ModLog.Info("Ctrl+L: dropped a Health Potion next to you.");
    }
}
