namespace NGame.Inputs.Desktop;



public sealed class JoystickButtonPressedEventArgs(
	int joystickId,
	int button
) : EventArgs
{
	public int JoystickId { get; } = joystickId;
	public int Button { get; } = button;
}
