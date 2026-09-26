namespace NGame.Inputs.Desktop;



public sealed class JoystickButtonReleasedEventArgs(
	int joystickId,
	int button
) : EventArgs
{
	public int JoystickId { get; } = joystickId;
	public int Button { get; } = button;
}
