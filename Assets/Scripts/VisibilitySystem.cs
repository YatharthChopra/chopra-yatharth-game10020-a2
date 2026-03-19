// Manages the player's vision radius using a URP Light2D component.
// Listens to OnPlayerSteamStatusChanged and reduces/restores the light radius accordingly.

using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class VisibilitySystem : MonoBehaviour
{
    [Header("Vision Settings")]
    public float normalLightRadius = 5f;
    public float steamLightRadius = 2f;
    public float transitionSpeed = 3f;

    private Light2D playerLight;
    private float targetRadius;

    // Track how many steam sources are currently affecting the player
    // (using a count instead of bool handles overlapping steam clouds correctly)
    private int activeSteamSources = 0;

    void Start()
    {
        playerLight = GetComponent<Light2D>();

        // Start at full vision radius
        targetRadius = normalLightRadius;
        playerLight.pointLightOuterRadius = normalLightRadius;
    }

    void OnEnable()
    {
        // Listen for steam status changes from PlayerController
        ElementEventChannel.OnPlayerSteamStatusChanged += HandlePlayerSteamStatus;
    }

    void OnDisable()
    {
        ElementEventChannel.OnPlayerSteamStatusChanged -= HandlePlayerSteamStatus;
    }

    void Update()
    {
        // Smoothly move the light radius toward our target each frame.
        // Lerp = Linear Interpolation — it moves a fraction of the remaining distance per frame,
        // which creates a smooth ease-in/ease-out feel rather than a hard snap.
        playerLight.pointLightOuterRadius = Mathf.Lerp(
            playerLight.pointLightOuterRadius,
            targetRadius,
            Time.deltaTime * transitionSpeed
        );
    }

    // Called by the event channel when the player steps onto or off a steam tile
    private void HandlePlayerSteamStatus(bool inSteam)
    {
        if (inSteam)
        {
            // Player entered steam — make sure the count is at least 1, then reduce vision
            activeSteamSources = Mathf.Max(activeSteamSources, 1);
            targetRadius = steamLightRadius;
            Debug.Log("VisibilitySystem: Vision reduced (player in steam).");
        }
        else
        {
            // Player left steam — clear the count and restore vision
            activeSteamSources = 0;
            targetRadius = normalLightRadius;
            Debug.Log("VisibilitySystem: Vision restored.");
        }
    }
}
