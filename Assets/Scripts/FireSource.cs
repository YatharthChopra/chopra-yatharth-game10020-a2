// Represents a fire tile in the dungeon. Spreads to adjacent tiles over time.

using UnityEngine;
using System.Collections;

public class FireSource : MonoBehaviour, IElemental, IInteractable
{
    [Header("Fire Properties")]
    public float spreadInterval = 2f;
    public int maxSpreadTiles = 3;
    public float lifetime = 15f;
    public GameObject fireSourcePrefab;
    public bool canSpread = true;

    // --- IElemental ---
    public ElementType Element => ElementType.Fire;

    private bool isActive = true;
    private int spreadCount = 0;           // how many tiles we've spread to so far
    private Vector2Int tilePosition;       // which grid tile this fire is on

    void Start()
    {
        // Figure out our tile position from our world position
        tilePosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y)
        );

        // Tell TileManager that this tile is now on fire
        TileManager.Instance.SetTileState(tilePosition, ElementType.Fire);

        // Start the spread and lifetime countdown coroutines
        StartCoroutine(SpreadRoutine());
        StartCoroutine(LifetimeRoutine());
    }

    // --- IElemental ---

    // Called when another element contacts this fire.
    // Returns true if a state change happened (so the caller knows it worked).
    public bool ReactTo(IElemental other)
    {
        // The only thing that puts out fire is water
        if (other.Element == ElementType.Water && isActive)
        {
            Extinguish();
            return true;
        }
        return false;
    }

    // --- IInteractable ---

    // Player can interact with fire — mostly just a warning
    public void Interact(PlayerController player)
    {
        Debug.Log("FireSource: Don't touch that! Use water instead.");
    }

    public bool CanInteract()
    {
        return isActive;
    }

    // --- FIRE BEHAVIOR ---

    // Extinguish this fire. Called by ReactTo() when water contacts it.
    public void Extinguish()
    {
        if (!isActive) return;
        isActive = false;

        ElementEventChannel.RaiseFireWaterContact();
        ElementEventChannel.RaiseFireExtinguished(tilePosition);
        Destroy(gameObject, 0.1f);
    }

    // Coroutine: every spreadInterval seconds, try to spread to an adjacent empty tile.
    private IEnumerator SpreadRoutine()
    {
        // Spawned clones have canSpread = false so they don't create MORE clones.
        // Only the original fire tile (canSpread = true) actually grows.
        if (!canSpread) yield break;

        while (isActive && spreadCount < maxSpreadTiles)
        {
            yield return new WaitForSeconds(spreadInterval);
            if (!isActive) yield break;
            TrySpread();
        }
    }

    // Coroutine: fire burns out on its own after lifetime seconds.
    private IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);
        if (isActive)
        {
            isActive = false;
            TileManager.Instance.SetTileState(tilePosition, ElementType.None);
            Destroy(gameObject);
        }
    }

    // Try to grow fire to one adjacent empty tile.
    private void TrySpread()
    {
        var adjacentTiles = TileManager.Instance.GetAdjacentTiles(tilePosition);

        foreach (var tile in adjacentTiles)
        {
            // Only spread to tiles that have nothing on them yet
            if (TileManager.Instance.GetTileState(tile) == ElementType.None)
            {
                Vector3 worldPos = new Vector3(tile.x, tile.y, 0f);
                GameObject newFire = Instantiate(fireSourcePrefab, worldPos, Quaternion.identity);

                // Mark the clone so it DOESN'T spread further.
                FireSource newFireSource = newFire.GetComponent<FireSource>();
                if (newFireSource != null) newFireSource.canSpread = false;

                spreadCount++;
                break; // only spread to one tile per tick
            }
        }
    }
}
