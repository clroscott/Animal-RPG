namespace AnimalRPG.Core;

// Two independent influences, not a ratio or a normalization budget.
public static class AncestryPlane
{
    public static (float X, float Y) Position(float horizontal, float vertical) =>
        (Math.Clamp(horizontal / 100, 0, 1), 1 - Math.Clamp(vertical / 100, 0, 1));

    public static (float Horizontal, float Vertical) Influences(float x, float y) =>
        (Math.Clamp(x, 0, 1) * 100, (1 - Math.Clamp(y, 0, 1)) * 100);
}
