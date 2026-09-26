using System.Numerics;
using NGame.Inputs.Desktop;
using Silk.NET.Input;
using MouseButton = Silk.NET.Input.MouseButton;

namespace NGame.Platform.Desktop.Inputs;



internal class DesktopRawInputRaiser(
	DesktopRawInputListener desktopRawInputListener
)
{
	public void OnTextEntered(IKeyboard keyboard, char c)
	{
		var text = c.ToString();
		var eventArgs = new TextEnteredEventArgs(text);
		desktopRawInputListener.RaiseTextEntered(eventArgs);
	}


	public void OnKeyPressed(IKeyboard keyboard, Key key, int arg3)
	{
		var keyCode = key.ToNGameKeyCode();
		var eventArgs = new KeyPressedEventArgs(keyCode);
		desktopRawInputListener.RaiseKeyPressed(eventArgs);
	}


	public void OnKeyReleased(IKeyboard keyboard, Key key, int arg3)
	{
		var keyCode = key.ToNGameKeyCode();
		var eventArgs = new KeyReleasedEventArgs(keyCode);
		desktopRawInputListener.RaiseKeyReleased(eventArgs);
	}


	public void OnMouseWheelScrolled(IMouse mouse, ScrollWheel scrollWheel)
	{
		var direction =
			Math.Abs(scrollWheel.Y) > 0.01f
				? MouseWheelDirection.Horizontal
				: MouseWheelDirection.Vertical;

		var delta =
			direction == MouseWheelDirection.Horizontal
				? scrollWheel.X
				: scrollWheel.Y;


		var position = mouse.Position;
		var eventArgs = new MouseWheelScrolledEventArgs(direction, delta, position);
		desktopRawInputListener.RaiseMouseWheelScrolled(eventArgs);
	}


	public void OnMouseButtonPressed(IMouse mouse, MouseButton button)
	{
		var mouseButton = button.ToNGameMouseButton();
		var position = mouse.Position;
		var eventArgs = new MouseButtonPressedEventArgs(mouseButton, position);
		desktopRawInputListener.RaiseMouseButtonPressed(eventArgs);
	}


	public void OnMouseButtonReleased(IMouse mouse, MouseButton button)
	{
		var mouseButton = button.ToNGameMouseButton();
		var position = mouse.Position;
		var eventArgs = new MouseButtonReleasedEventArgs(mouseButton, position);
		desktopRawInputListener.RaiseMouseButtonReleased(eventArgs);
	}


	public void OnMouseMoved(IMouse mouse, Vector2 position)
	{
		var eventArgs = new MouseMovedEventArgs(position);
		desktopRawInputListener.RaiseMouseMoved(eventArgs);
	}


	public void OnJoystickButtonPressed(IJoystick joystick, Button button)
	{
		var joystickId = joystick.Index;
		var nGameButton = button.Index;
		var eventArgs = new JoystickButtonPressedEventArgs(joystickId, nGameButton);
		desktopRawInputListener.RaiseJoystickButtonPressed(eventArgs);
	}


	public void OnJoystickButtonReleased(IJoystick joystick, Button button)
	{
		var joystickId = joystick.Index;
		var nGameButton = button.Index;
		var eventArgs = new JoystickButtonReleasedEventArgs(joystickId, nGameButton);
		desktopRawInputListener.RaiseJoystickButtonReleased(eventArgs);
	}


	public void OnJoystickMoved(IJoystick joystick, Axis axis)
	{
		var joystickId = joystick.Index;
		var nGameAxis = axis.ToNGameAxis();
		var value = axis.Position;
		var eventArgs = new JoystickAxisMovedEventArgs(joystickId, nGameAxis, value);
		desktopRawInputListener.RaiseJoystickMoved(eventArgs);
	}
}
