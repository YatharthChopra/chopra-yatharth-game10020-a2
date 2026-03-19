// Destroys the GameObject it's attached to after a set delay.
// Used on spawned water tile visuals so they clean themselves up
// after the water has passed through, keeping the scene tidy.

using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float delay = 2f;

    void Start()
    {
        Destroy(gameObject, delay);
    }
}
