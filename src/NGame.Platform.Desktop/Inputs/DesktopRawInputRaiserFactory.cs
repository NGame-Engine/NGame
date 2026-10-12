using NGame.Engine;
using NGame.Inputs.Desktop;

namespace NGame.Platform.Desktop.Inputs;



internal class DesktopRawInputRaiserFactory(
	InputContextWrapper inputContextWrapper,
	DesktopRawInputListener desktopRawInputListener
) : IFactory<DesktopRawInputRaiser>
{
	public DesktopRawInputRaiser Create()
	{
		var desktopRawInputRaiser =
			new DesktopRawInputRaiser(desktopRawInputListener);

		var inputContext = inputContextWrapper.InputContext;

		foreach (var keyboard in inputContext.Keyboards)
		{
			keyboard.KeyDown += desktopRawInputRaiser.OnKeyPressed;
			keyboard.KeyUp += desktopRawInputRaiser.OnKeyReleased;
			keyboard.KeyChar += desktopRawInputRaiser.OnTextEntered;
		}

		foreach (var mouse in inputContext.Mice)
		{
			mouse.MouseDown += desktopRawInputRaiser.OnMouseButtonPressed;
			mouse.MouseUp += desktopRawInputRaiser.OnMouseButtonReleased;
			mouse.MouseMove += desktopRawInputRaiser.OnMouseMoved;
			mouse.Scroll += desktopRawInputRaiser.OnMouseWheelScrolled;
		}

		foreach (var joystick in inputContext.Joysticks)
		{
			joystick.ButtonDown += desktopRawInputRaiser.OnJoystickButtonPressed;
			joystick.ButtonUp += desktopRawInputRaiser.OnJoystickButtonReleased;
			joystick.AxisMoved += desktopRawInputRaiser.OnJoystickMoved;
		}

		return desktopRawInputRaiser;
	}
}
