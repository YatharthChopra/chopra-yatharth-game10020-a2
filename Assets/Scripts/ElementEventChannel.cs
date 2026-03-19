// This is the central "announcement board" for the whole elemental system.
// Instead of scripts talking directly to each other, they post announcements here.

using UnityEngine;
using UnityEngine.Events;

public static class ElementEventChannel
{
    // Raised when a fire tile gets put out by water.
    // Vector2Int = which tile it happened on, so SteamSpawner knows where to create steam.
    public static event System.Action<Vector2Int> OnFireExtinguished;

    // Raised when a steam cloud finishes spawning and becomes active.
    public static event System.Action<Vector2Int, int> OnSteamCreated;

    // Raised when a steam cloud fully dissipates and disappears.
    // Vector2Int = where the steam was centered, so TileManager knows what to clear.
    public static event System.Action<Vector2Int> OnSteamDissipated;

    // Raised by PlayerController when the player steps onto or off of a steam tile.
    public static event System.Action<bool> OnPlayerSteamStatusChanged;

    // This fires at the exact moment fire and water first make contact.
    public static UnityEvent OnFireWaterContact = new UnityEvent();


    // --- Raise Methods ---
    // The ?. operator null-checks before calling — if nobody is listening, nothing crashes.

    public static void RaiseFireExtinguished(Vector2Int tile)
    {
        OnFireExtinguished?.Invoke(tile);
        Debug.Log($"[Event] Fire extinguished at tile {tile}");
    }

    public static void RaiseSteamCreated(Vector2Int origin, int radius)
    {
        OnSteamCreated?.Invoke(origin, radius);
        Debug.Log($"[Event] Steam created at {origin}, radius {radius}");
    }

    public static void RaiseSteamDissipated(Vector2Int tile)
    {
        OnSteamDissipated?.Invoke(tile);
        Debug.Log($"[Event] Steam dissipated at tile {tile}");
    }

    public static void RaisePlayerSteamStatusChanged(bool inSteam)
    {
        OnPlayerSteamStatusChanged?.Invoke(inSteam);
        Debug.Log($"[Event] Player steam status changed: inSteam = {inSteam}");
    }

    public static void RaiseFireWaterContact()
    {
        OnFireWaterContact?.Invoke();
        Debug.Log("[Event] Fire and water made contact!");
    }
}
