// A water source the player can activate. When activated, water flows tile by tile
// in a set direction, extinguishing any fire it touches.
// Design doc spec: flow direction is set per-source, extinguish radius = 1 tile.

using UnityEngine;
using System.Collections;

public class WaterSource : MonoBehaviour, IElemental, IInteractable
{
    [Header("Water Properties")]
    public Vector2Int flowDirection = Vector2Int.right;
    public int flowRange = 5;
    public float flowSpeed = 0.3f;
    public int extinguishRadius = 1;
    public GameObject waterTilePrefab;

    // --- IElemental ---
    public ElementType Element => ElementType.Water;

    private bool hasActivated = false; // one-use activation
    private Vector2Int tilePosition;

    void Start()
    {
        // Figure out tile position from world position
        tilePosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y)
        );

        TileManager.Instance.SetTileState(tilePosition, ElementType.Water);
    }

    // --- IElemental ---

    // Water doesn't react to elements, it acts on them. So this always returns false.
    public bool ReactTo(IElemental other)
    {
        return false;
    }

    // --- IInteractable ---

    // Player presses E near this -> water starts flowing in flowDirection
    public void Interact(PlayerController player)
    {
        if (!hasActivated)
        {
            hasActivated = true;
            StartCoroutine(FlowRoutine());
        }
    }

    public bool CanInteract()
    {
        // Can only be activated once per game (or scene reset)
        return !hasActivated;
    }

    // --- WATER BEHAVIOR ---

    // Coroutine: move water one tile at a time in flowDirection, checking for fire each step.
    // yield return WaitForSeconds pauses this method without freezing the whole game.
    private IEnumerator FlowRoutine()
    {
        Vector2Int currentTile = tilePosition;

        for (int i = 0; i < flowRange; i++)
        {
            currentTile += flowDirection; // step one tile in the flow direction

            // We destroy it after 2 seconds so it cleans up automatically.
            if (waterTilePrefab != null)
            {
                GameObject waterVisual = Instantiate(waterTilePrefab, new Vector3(currentTile.x, currentTile.y, 0f), Quaternion.identity);
                Destroy(waterVisual, 4f); // longer lifetime so player can actually see the water trail
            }

            // Check if there's fire nearby and put it out
            ExtinguishFireInRadius(currentTile);

            yield return new WaitForSeconds(flowSpeed); // wait before moving to the next tile
        }

        // After the water finishes flowing, clear our source tile state
        TileManager.Instance.SetTileState(tilePosition, ElementType.None);
    }

    // Check all tiles within extinguishRadius of the current flow position for fire.
    // If fire is found, tell it to react to water.
    private void ExtinguishFireInRadius(Vector2Int center)
    {
        var tiles = TileManager.Instance.GetTilesInRadius(center, extinguishRadius);

        foreach (var tile in tiles)
        {
            if (TileManager.Instance.TileHasElement(tile, ElementType.Fire))
            {
                // Find the FireSource GameObject at that tile position using a physics overlap
                Collider2D col = Physics2D.OverlapPoint(new Vector2(tile.x, tile.y));
                if (col != null)
                {
                    FireSource fire = col.GetComponent<FireSource>();
                    if (fire != null)
                    {
                        // Tell fire to react to water — fire.ReactTo(water) calls fire.Extinguish()
                        fire.ReactTo(this);
                    }
                }
            }
        }
    }
}
