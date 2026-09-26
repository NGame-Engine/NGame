using System.Numerics;
using NGame.Engine;

namespace NGame.Inputs.Desktop;



public sealed class MouseButtonReleasedEventArgs(
	MouseButton mouseButton,
	Vector2 position
) : EventArgs
{
	public MouseButton MouseButton { get; } = mouseButton;
	public Vector2 Position { get; } = position;
}
