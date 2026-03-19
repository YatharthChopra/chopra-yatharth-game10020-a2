// Manages the tile grid — tracks which tiles have fire, water, or steam on them.

using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    // Singleton — only one TileManager should exist, and other scripts access it via TileManager.Instance
    public static TileManager Instance;

    // Dictionary maps a tile grid coordinate to what element is currently on that tile.
    private Dictionary<Vector2Int, ElementType> tileStates = new Dictionary<Vector2Int, ElementType>();

    void Awake()
    {
        // Singleton setup — destroy any duplicate TileManagers
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        // Subscribe to events so TileManager keeps the grid up to date automatically.
        // This way, TileManager doesn't need to be told directly it just listens.
        ElementEventChannel.OnFireExtinguished += HandleFireExtinguished;
        ElementEventChannel.OnSteamCreated += HandleSteamCreated;
        ElementEventChannel.OnSteamDissipated += HandleSteamDissipated;
    }

    void OnDisable()
    {
        // Always unsubscribe in OnDisable to prevent memory leaks
        ElementEventChannel.OnFireExtinguished -= HandleFireExtinguished;
        ElementEventChannel.OnSteamCreated -= HandleSteamCreated;
        ElementEventChannel.OnSteamDissipated -= HandleSteamDissipated;
    }

    // --- PUBLIC API ---

    // Set what element is on a tile. Called by FireSource, WaterSource when they spawn.
    public void SetTileState(Vector2Int tile, ElementType element)
    {
        tileStates[tile] = element;
    }

    // Get what element is currently on a given tile.
    // Returns ElementType.None if we've never set anything there.
    public ElementType GetTileState(Vector2Int tile)
    {
        return tileStates.TryGetValue(tile, out ElementType el) ? el : ElementType.None;
    }

    // Check if a tile has a specific element on it.
    public bool TileHasElement(Vector2Int tile, ElementType element)
    {
        return GetTileState(tile) == element;
    }

    // Returns all 4 tiles directly adjacent to the given tile (up, down, left, right).
    // Used by FireSource to check where fire can spread.
    public List<Vector2Int> GetAdjacentTiles(Vector2Int tile)
    {
        return new List<Vector2Int>
        {
            tile + Vector2Int.up,
            tile + Vector2Int.down,
            tile + Vector2Int.left,
            tile + Vector2Int.right
        };
    }

    // Returns all tiles within a given radius of a center tile.
    // Used by SteamCloud to mark a whole area as steamy.
    public List<Vector2Int> GetTilesInRadius(Vector2Int center, int radius)
    {
        List<Vector2Int> tiles = new List<Vector2Int>();

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                // Manhattan distance check — |x| + |y| <= radius gives a diamond shape
                if (Mathf.Abs(x) + Mathf.Abs(y) <= radius)
                {
                    tiles.Add(center + new Vector2Int(x, y));
                }
            }
        }

        return tiles;
    }

    // --- EVENT LISTENERS ---

    // When fire is extinguished, clear that tile so other scripts know it's gone
    private void HandleFireExtinguished(Vector2Int tile)
    {
        if (tileStates.ContainsKey(tile) && tileStates[tile] == ElementType.Fire)
        {
            tileStates[tile] = ElementType.None;
        }
    }

    // When steam is created, mark all tiles in its radius as Steam
    private void HandleSteamCreated(Vector2Int origin, int radius)
    {
        foreach (Vector2Int tile in GetTilesInRadius(origin, radius))
        {
            tileStates[tile] = ElementType.Steam;
        }
    }

    // When steam dissipates, clear all its tiles back to None
    private void HandleSteamDissipated(Vector2Int origin)
    {
        // Use radius 3 (max from design doc) to be sure we clear everything
        foreach (Vector2Int tile in GetTilesInRadius(origin, 3))
        {
            if (GetTileState(tile) == ElementType.Steam)
            {
                tileStates[tile] = ElementType.None;
            }
        }
    }
}
