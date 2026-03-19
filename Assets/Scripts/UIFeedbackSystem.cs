// Updates the HUD in response to elemental events. Pure listener — never raises events itself.

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIFeedbackSystem : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI statusText;
    public Image steamOverlay;
    public GameObject visionImpairedPanel;

    void Awake()
    {
        // Make sure nothing is visible at the start
        SetStatus("", Color.white);
        if (visionImpairedPanel != null) visionImpairedPanel.SetActive(false);
        if (steamOverlay != null)
        {
            Color c = steamOverlay.color;
            c.a = 0f;
            steamOverlay.color = c;
        }
    }

    void OnEnable()
    {
        // Subscribe to all the events we care about
        ElementEventChannel.OnSteamCreated += HandleSteamCreated;
        ElementEventChannel.OnSteamDissipated += HandleSteamDissipated;
        ElementEventChannel.OnPlayerSteamStatusChanged += HandlePlayerSteamStatus;
        ElementEventChannel.OnFireExtinguished += HandleFireExtinguished;
    }

    void OnDisable()
    {
        // Unsubscribe to prevent errors if this object is destroyed while events fire
        ElementEventChannel.OnSteamCreated -= HandleSteamCreated;
        ElementEventChannel.OnSteamDissipated -= HandleSteamDissipated;
        ElementEventChannel.OnPlayerSteamStatusChanged -= HandlePlayerSteamStatus;
        ElementEventChannel.OnFireExtinguished -= HandleFireExtinguished;
    }

    // --- LISTENERS ---

    // Listener 1: Show a warning that steam is now present in the level
    private void HandleSteamCreated(Vector2Int origin, int radius)
    {
        SetStatus("Steam Active", Color.cyan);
    }

    // Listener 2: Clear the steam warning when it clears up
    private void HandleSteamDissipated(Vector2Int origin)
    {
        SetStatus("", Color.white);
    }

    // Listener 3: Show/hide the vision overlay based on whether the player is IN steam
    private void HandlePlayerSteamStatus(bool inSteam)
    {
        // Show or hide the "you can't see well" panel
        if (visionImpairedPanel != null)
        {
            visionImpairedPanel.SetActive(inSteam);
        }

        // Fade the full-screen overlay in or out
        // A semi-transparent grey overlay simulates the visual murkiness of steam
        if (steamOverlay != null)
        {
            Color c = steamOverlay.color;
            c.a = inSteam ? 0.45f : 0f;
            steamOverlay.color = c;
        }

        SetStatus(inSteam ? "Vision Impaired" : "", inSteam ? Color.grey : Color.white);
    }

    // Listener 4: Flash a message confirming that the fire was successfully put out
    private void HandleFireExtinguished(Vector2Int tile)
    {
        SetStatus("Fire Extinguished!", Color.yellow);

        // We cancel any previous pending clear first so messages don't stack weirdly.
        CancelInvoke(nameof(ClearStatus));
        Invoke(nameof(ClearStatus), 1.5f); // clear the message after 1.5 seconds
    }

    // --- HELPERS ---

    private void SetStatus(string message, Color color)
    {
        if (statusText == null) return;
        statusText.text = message;
        statusText.color = color;
    }

    private void ClearStatus()
    {
        SetStatus("", Color.white);
    }
}
