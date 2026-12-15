namespace NGame.Inputs.Desktop;



public sealed class JoystickConnectedEventArgs(int joystickId) : EventArgs
{
	public int JoystickId { get; } = joystickId;
}
