namespace NGame.Inputs.Mobile;



public enum SwipeDirection
{
	Unknown,
	Right,
	Left,
	Up,
	Down
}



public class SwipedEventArgs(SwipeDirection direction) : EventArgs
{
	public SwipeDirection Direction { get; } = direction;
}
