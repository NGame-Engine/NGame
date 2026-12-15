using System.Numerics;

namespace NGame.Inputs.Mobile;



public class PanEventArgs(
	int gestureId,
	GestureStatus statusType,
	Vector2 totalChangeSinceBeginning
)
	: EventArgs
{
	/// <summary>Gets the identifier for the gesture that raised the event.</summary>
	public int GestureId { get; } = gestureId;

	public GestureStatus StatusType { get; } = statusType;
	public Vector2 TotalChangeSinceBeginning { get; } = totalChangeSinceBeginning;
}
