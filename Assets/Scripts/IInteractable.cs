// Interface for any object the player can directly interact with (press E near it).
// Using an interface here means FireSource and WaterSource can both be treated as
// "interactable" without sharing a base class, keeps things modular.
//
// The player reference is passed in so the interactable object knows WHO is interacting.
// Useful if interactions should behave differently depending on player state or inventory.

public interface IInteractable
{
    void Interact(PlayerController player);

    // Returns true if this object is currently in a state where interaction makes sense.
    bool CanInteract();
}
