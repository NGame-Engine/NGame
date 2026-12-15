using NGame.Engine;

namespace NGame.Inputs.Desktop;



public sealed class JoystickAxisMovedEventArgs(
	int joystickId,
	JoystickAxis joystickAxis,
	float value
) : EventArgs
{
	public int JoystickId { get; } = joystickId;
	public JoystickAxis JoystickAxis { get; } = joystickAxis;
	public float Value { get; } = value;
}
