namespace NGame.Rendering;



/// <summary>
/// A clipping rectangle in surface pixels, with its origin at the top-left.
/// </summary>
public readonly record struct ScissorRect(int X, int Y, int Width, int Height);
