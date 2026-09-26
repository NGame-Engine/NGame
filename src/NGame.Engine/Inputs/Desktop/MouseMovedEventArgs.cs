using System.Numerics;

namespace NGame.Inputs.Desktop;



public sealed class MouseMovedEventArgs(Vector2 position) : EventArgs
{
	public Vector2 Position { get; } = position;
}
