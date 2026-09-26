using System.Numerics;

namespace NGame.Inputs.Desktop;



public sealed class MouseWheelScrolledEventArgs(
	MouseWheelDirection direction,
	float delta,
	Vector2 position
)
	: EventArgs
{
	public MouseWheelDirection Direction { get; } = direction;
	public float Delta { get; } = delta;
	public Vector2 Position { get; } = position;
}



public enum MouseWheelDirection
{
	Horizontal,
	Vertical
}
