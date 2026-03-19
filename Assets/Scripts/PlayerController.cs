// Handles tile-based movement and interaction with IInteractable objects.
// Raises OnPlayerSteamStatusChanged when the player steps onto or off a steam tile.

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveDelay = 0.15f;

    // The tile grid position the player is currently standing on
    private Vector2Int tilePosition;

    // Timer to prevent the player from moving multiple tiles in one frame when holding a key
    private float moveTimer = 0f;

    // Whether the player is currently standing on a steam tile
    private bool isInSteam = false;

    void Start()
    {
        // Convert starting world position to tile position
        tilePosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y)
        );
    }

    void Update()
    {
        // Count down the movement timer every frame
        moveTimer -= Time.deltaTime;

        HandleMovementInput();
        HandleInteractInput();
    }

    // --- MOVEMENT ---

    private void HandleMovementInput()
    {
        // If the timer hasn't hit 0 yet, don't allow movement
        // This creates the tile-by-tile feel
        if (moveTimer > 0f) return;

        Vector2Int direction = Vector2Int.zero;

        // Read input — only one direction at a time (else-if means priority: up > down > left > right)
        if      (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))    direction = Vector2Int.up;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))  direction = Vector2Int.down;
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))  direction = Vector2Int.left;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) direction = Vector2Int.right;

        if (direction != Vector2Int.zero)
        {
            MoveToTile(tilePosition + direction);
            moveTimer = moveDelay; // reset timer to prevent instant next step
        }
    }

    // Move the player to a new tile and snap their position to it
    private void MoveToTile(Vector2Int targetTile)
    {
        tilePosition = targetTile;
        transform.position = new Vector3(tilePosition.x, tilePosition.y, 0f);

        // After every move, check if we walked onto or off of steam
        CheckSteamStatus();
    }

    // Check if the current tile has steam on it, and fire an event if our status changed
    private void CheckSteamStatus()
    {
        bool onSteam = TileManager.Instance.TileHasElement(tilePosition, ElementType.Steam);

        // Only raise the event if the status actually changed (entering or leaving steam)
        if (onSteam != isInSteam)
        {
            isInSteam = onSteam;
            // Raise the event — VisibilitySystem, AudioFeedbackSystem, UIFeedbackSystem all listen
            ElementEventChannel.RaisePlayerSteamStatusChanged(isInSteam);
        }
    }

    // --- INTERACTION ---

    private void HandleInteractInput()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;

        // Check all 4 tiles adjacent to the player for interactable objects
        var adjacentTiles = TileManager.Instance.GetAdjacentTiles(tilePosition);

        foreach (var tile in adjacentTiles)
        {
            // Use a physics overlap to find any GameObject at that tile's world position
            Collider2D col = Physics2D.OverlapPoint(new Vector2(tile.x, tile.y));
            if (col == null) continue;

            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable != null && interactable.CanInteract())
            {
                interactable.Interact(this); // pass ourselves so the object knows who's interacting
                break; // only interact with one object per button press
            }
        }
    }

    // --- PUBLIC API ---

    // Other scripts can call this to find out where the player is
    public Vector2Int GetTilePosition()
    {
        return tilePosition;
    }
}
