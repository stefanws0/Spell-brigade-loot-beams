// COMPILE-CHECK STUB ONLY - the game classes SpellBrigadeLootBeams uses, with the same names and member names as the
// real interop (checked against the 1.3 type dump in the project files). Bodies are dummies.
using System;
using UnityEngine;

namespace Unity.Netcode
{
    public class NetworkBehaviour : MonoBehaviour
    {
        public NetworkBehaviour(IntPtr pointer) : base(pointer) { }
        public bool IsOwner => false;
        public bool IsServer => false;
        public ulong OwnerClientId => 0;
    }
}

public class NetworkSingleton<T> : Unity.Netcode.NetworkBehaviour
{
    public NetworkSingleton(IntPtr pointer) : base(pointer) { }
    public static T Instance => default;
}

public class GameplayPlayer : Unity.Netcode.NetworkBehaviour
{
    public GameplayPlayer(IntPtr pointer) : base(pointer) { }
}

public class GameplayPlayerIdentity : Unity.Netcode.NetworkBehaviour
{
    public GameplayPlayerIdentity(IntPtr pointer) : base(pointer) { }
    public GameplayPlayer currentGameplayPlayer => null;
}

public enum PointerType { Player, ReviveZone, Objective, ObjectiveComponent, ArtifactPickup, MagnetPickup, HealthPickup, Boss, Danger }

public class ScreenPointer : MonoBehaviour
{
    public ScreenPointer(IntPtr pointer) : base(pointer) { }
    public PointerType pointerType => default;
}

public class ScreenPointerManager : MonoBehaviour
{
    public ScreenPointerManager(IntPtr pointer) : base(pointer) { }
    public static ScreenPointerManager Instance => null;
    public Il2CppSystem.Collections.Generic.Dictionary<Transform, ScreenPointer> activePointers => null;
}

public class PickupSpawner : NetworkSingleton<PickupSpawner>
{
    public PickupSpawner(IntPtr pointer) : base(pointer) { }
    public GameObject HealthPickupPrefab => null;
    public void SpawnPickup(Vector3 position, Quaternion rotation, GameObject pickup) { }
}
