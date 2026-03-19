// Spawned automatically when fire is extinguished by water.
// Grows in opacity over time (thickening steam), then fades and disappears.
//
// Raises:
//   - ElementEventChannel.OnSteamCreated    (on Start, so TileManager and VisibilitySystem react)
//   - ElementEventChannel.OnSteamDissipated (when expired, so TileManager clears the tiles)

using UnityEngine;
using System.Collections;

public class SteamCloud : MonoBehaviour, IElemental
{
    [Header("Steam Properties")]
    public float duration = 4f;
    public int radius = 3;
    public SpriteRenderer spriteRenderer;

    // --- IElemental ---
    public ElementType Element => ElementType.Steam;

    private Vector2Int tilePosition;

    void Start()
    {
        // Figure out our tile position
        tilePosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.y)
        );

        // Announce that steam is now active at this location.
        // TileManager will mark the tiles, VisibilitySystem will listen too.
        ElementEventChannel.RaiseSteamCreated(tilePosition, radius);

        // Start the opacity animation and the dissipation timer
        StartCoroutine(OpacityRoutine());
        StartCoroutine(DissipateRoutine());
    }

    // --- IElemental ---

    // Steam doesn't react to other elements in this version
    public bool ReactTo(IElemental other)
    {
        return false;
    }

    // --- STEAM BEHAVIOR ---

    // Animate the steam's opacity: fade IN (thicken), hold, then fade OUT (dissipate).
    private IEnumerator OpacityRoutine()
    {
        if (spriteRenderer == null) yield break; // no renderer = skip visual

        float elapsed = 0f;
        float growTime = duration * 0.6f;   // spend 60% of lifetime growing
        float holdTime = duration * 0.2f;   // spend 20% at peak opacity
        float fadeTime = duration * 0.2f;   // spend 20% fading out

        // Phase 1: Fade in (steam thickens)
        while (elapsed < growTime)
        {
            elapsed += Time.deltaTime;
            SetAlpha(Mathf.Lerp(0f, 0.85f, elapsed / growTime));
            yield return null; // wait one frame, then continue the loop
        }

        // Phase 2: Hold at peak opacity
        yield return new WaitForSeconds(holdTime);

        // Phase 3: Fade out (steam thins)
        elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            SetAlpha(Mathf.Lerp(0.85f, 0f, elapsed / fadeTime));
            yield return null;
        }
    }

    // After duration, raise the dissipated event and destroy this cloud.
    private IEnumerator DissipateRoutine()
    {
        yield return new WaitForSeconds(duration);

        // Let TileManager and other listeners know steam is gone
        ElementEventChannel.RaiseSteamDissipated(tilePosition);

        Destroy(gameObject);
    }

    // Helper to set the sprite's transparency level
    private void SetAlpha(float alpha)
    {
        Color c = spriteRenderer.color;
        c.a = alpha;
        spriteRenderer.color = c;
    }
}
