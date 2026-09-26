namespace NGame.Inputs.Desktop;



public sealed class JoystickDisconnectedEventArgs(int joystickId) : EventArgs
{
	public int JoystickId { get; } = joystickId;
}
