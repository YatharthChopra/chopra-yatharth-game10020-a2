// Listens for OnFireExtinguished events and spawns a SteamCloud at that tile position.
// This script does ONE job: hear "fire went out" → create steam there.
// Listens to:
//   - ElementEventChannel.OnFireExtinguished

using UnityEngine;

public class SteamSpawner : MonoBehaviour
{
    public GameObject steamCloudPrefab;

    void OnEnable()
    {
        // Subscribe: when fire is extinguished somewhere, we spawn steam there.
        ElementEventChannel.OnFireExtinguished += HandleFireExtinguished;
    }

    void OnDisable()
    {
        // Unsubscribe to prevent errors if this object is destroyed while events are still firing
        ElementEventChannel.OnFireExtinguished -= HandleFireExtinguished;
    }

    // This method is called every time a fire tile is extinguished by water
    private void HandleFireExtinguished(Vector2Int tile)
    {
        if (steamCloudPrefab == null)
        {
            Debug.LogWarning("SteamSpawner: No steamCloudPrefab assigned in the inspector!");
            return;
        }

        // Spawn the steam cloud at the world position of that tile
        Vector3 worldPos = new Vector3(tile.x, tile.y, 0f);
        Instantiate(steamCloudPrefab, worldPos, Quaternion.identity);
    }
}
