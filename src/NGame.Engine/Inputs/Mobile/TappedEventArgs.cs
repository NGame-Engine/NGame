using System.Numerics;

namespace NGame.Inputs.Mobile;



public class TappedEventArgs(Vector2 relativePosition) : EventArgs
{
	public Vector2 RelativePosition { get; } = relativePosition;
}
