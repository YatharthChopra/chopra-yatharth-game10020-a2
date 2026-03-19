// Interface for any object that has an elemental type and can react to other elements.
// Both FireSource and WaterSource implement this, which lets us check element types
// without knowing the exact class of the object.

public interface IElemental
{
    ElementType Element { get; }

    // Called when this object comes into contact with another elemental object.
    bool ReactTo(IElemental other);
}

// All the element types in our game.
// Kept outside the interface so any script can reference ElementType without implementing IElemental.
public enum ElementType
{
    None,
    Fire,
    Water,
    Steam
}
