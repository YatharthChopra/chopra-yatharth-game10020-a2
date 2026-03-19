// Plays audio in response to elemental events. Pure listener which never raises events itself.

using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioFeedbackSystem : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip fireWaterContactClip;
    public AudioClip steamAmbientClip;
    public AudioClip fireAmbientClip;    // looping crackle that plays while fire is alive

    private AudioSource audioSource;     // used for one-shot SFX
    private AudioSource ambientSource;   // separate source for the looping steam sound
    private AudioSource fireSource;      // separate source for the looping fire crackle

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Create a second AudioSource for the steam ambient loop
        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.loop = true;
        ambientSource.clip = steamAmbientClip;
        ambientSource.playOnAwake = false;
        ambientSource.volume = 0f;

        // Create a third AudioSource for the fire crackle loop
        fireSource = gameObject.AddComponent<AudioSource>();
        fireSource.loop = true;
        fireSource.clip = fireAmbientClip;
        fireSource.playOnAwake = false;
        fireSource.volume = 0.5f;
    }

    void Start()
    {
        // Fire is already in the scene at the start so begin playing the crackle immediately
        if (fireAmbientClip != null)
        {
            fireSource.Play();
        }
    }

    void OnEnable()
    {
        // Wire the UnityEvent for the fire+water contact sound.
        // OnFireWaterContact is a UnityEvent (not a C# event), so we use AddListener.
        ElementEventChannel.OnFireWaterContact.AddListener(HandleFireWaterContact);

        // Wire C# events for the rest — these use += like regular event subscriptions
        ElementEventChannel.OnFireExtinguished += HandleFireExtinguished;
        ElementEventChannel.OnSteamCreated += HandleSteamCreated;
        ElementEventChannel.OnSteamDissipated += HandleSteamDissipated;
        ElementEventChannel.OnPlayerSteamStatusChanged += HandlePlayerSteamStatus;
    }

    void OnDisable()
    {
        // Always unsubscribe to prevent memory leaks and ghost calls after this object is gone
        ElementEventChannel.OnFireWaterContact.RemoveListener(HandleFireWaterContact);
        ElementEventChannel.OnFireExtinguished -= HandleFireExtinguished;
        ElementEventChannel.OnSteamCreated -= HandleSteamCreated;
        ElementEventChannel.OnSteamDissipated -= HandleSteamDissipated;
        ElementEventChannel.OnPlayerSteamStatusChanged -= HandlePlayerSteamStatus;
    }

    // --- LISTENERS ---

    // Listener 1: Play the hissing SFX the moment fire and water make contact
    // Also stop the fire crackle here — steam is about to take over
    private void HandleFireWaterContact()
    {
        // Stop the fire crackle immediately when water hits
        fireSource.Stop();

        if (fireWaterContactClip != null)
        {
            // PlayOneShot plays a clip without interrupting what's already playing
            audioSource.PlayOneShot(fireWaterContactClip);
        }
    }

    // Listener 2: Stop fire crackle when fire burns out on its own (no water involved)
    private void HandleFireExtinguished(Vector2Int tile)
    {
        fireSource.Stop();
    }

    // Listener 3: Start the ambient steam sound when a steam cloud appears
    private void HandleSteamCreated(Vector2Int origin, int radius)
    {
        if (!ambientSource.isPlaying && steamAmbientClip != null)
        {
            ambientSource.Play();
            // Fade in from silence to 60% volume over 0.5 seconds
            StartCoroutine(FadeAmbient(0f, 0.6f, 0.5f));
        }
    }

    // Listener 4: Fade out and stop the ambient steam sound when steam dissipates
    private void HandleSteamDissipated(Vector2Int origin)
    {
        StartCoroutine(FadeAmbient(ambientSource.volume, 0f, 0.5f));
    }

    // Listener 5: Change audio pitch when the player is inside steam (simulates muffled hearing)
    private void HandlePlayerSteamStatus(bool inSteam)
    {
        // Lowering pitch slightly makes everything sound slightly muffled and eerie in steam
        audioSource.pitch = inSteam ? 0.85f : 1f;
        ambientSource.volume = inSteam ? 0.8f : 0.4f;
    }

    // Coroutine that smoothly fades the ambient audio volume from one value to another.
    // "from" = starting volume, "to" = target volume, "time" = how long the fade takes.
    private System.Collections.IEnumerator FadeAmbient(float from, float to, float time)
    {
        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            ambientSource.volume = Mathf.Lerp(from, to, elapsed / time);
            yield return null; // wait one frame before continuing
        }

        ambientSource.volume = to; // make sure we land exactly on the target

        // If we faded all the way to zero, stop the source to free up audio resources
        if (to <= 0f)
        {
            ambientSource.Stop();
        }
    }
}
