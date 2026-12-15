namespace NGame.Inputs.Desktop;



public class DesktopRawInputListener
{
	public event EventHandler<TextEnteredEventArgs>? TextEntered;
	public event EventHandler<KeyPressedEventArgs>? KeyPressed;
	public event EventHandler<KeyReleasedEventArgs>? KeyReleased;
	public event EventHandler<MouseWheelScrolledEventArgs>? MouseWheelScrolled;
	public event EventHandler<MouseButtonPressedEventArgs>? MouseButtonPressed;
	public event EventHandler<MouseButtonReleasedEventArgs>? MouseButtonReleased;
	public event EventHandler<MouseMovedEventArgs>? MouseMoved;
	public event EventHandler<JoystickButtonPressedEventArgs>? JoystickButtonPressed;
	public event EventHandler<JoystickButtonReleasedEventArgs>? JoystickButtonReleased;
	public event EventHandler<JoystickAxisMovedEventArgs>? JoystickAxisMoved;


	public void RaiseTextEntered(TextEnteredEventArgs eventArgs) =>
		TextEntered?.Invoke(this, eventArgs);


	public void RaiseKeyPressed(KeyPressedEventArgs eventArgs) =>
		KeyPressed?.Invoke(this, eventArgs);


	public void RaiseKeyReleased(KeyReleasedEventArgs eventArgs) =>
		KeyReleased?.Invoke(this, eventArgs);


	public void RaiseMouseWheelScrolled(MouseWheelScrolledEventArgs eventArgs) =>
		MouseWheelScrolled?.Invoke(this, eventArgs);


	public void RaiseMouseButtonPressed(MouseButtonPressedEventArgs eventArgs) =>
		MouseButtonPressed?.Invoke(this, eventArgs);


	public void RaiseMouseButtonReleased(MouseButtonReleasedEventArgs eventArgs) =>
		MouseButtonReleased?.Invoke(this, eventArgs);


	public void RaiseMouseMoved(MouseMovedEventArgs eventArgs) =>
		MouseMoved?.Invoke(this, eventArgs);


	public void RaiseJoystickButtonPressed(JoystickButtonPressedEventArgs eventArgs) =>
		JoystickButtonPressed?.Invoke(this, eventArgs);


	public void RaiseJoystickButtonReleased(JoystickButtonReleasedEventArgs eventArgs) =>
		JoystickButtonReleased?.Invoke(this, eventArgs);


	public void RaiseJoystickMoved(JoystickAxisMovedEventArgs eventArgs) =>
		JoystickAxisMoved?.Invoke(this, eventArgs);
}
