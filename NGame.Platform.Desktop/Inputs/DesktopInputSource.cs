using System.Numerics;
using NGame.Engine;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Inputs;



/// <summary>
/// Wires Silk.NET input events into the engine's <see cref="IInputRegistry"/>.
/// </summary>
internal sealed class DesktopInputSource
{
	private readonly IInputRegistry _registry;
	private readonly InputContextWrapper _inputContextWrapper;
	private readonly IView _view;

	private readonly Dictionary<int, JoystickHandle> _joysticks = [];

	private Guid _keyboardId;
	private Guid _mouseId;
	private Guid _mousePointerId;
	private bool _leftButtonDown;
	private char? _pendingHighSurrogate;


	public DesktopInputSource(
		IInputRegistry registry,
		InputContextWrapper inputContextWrapper,
		IView view
	)
	{
		_registry = registry;
		_inputContextWrapper = inputContextWrapper;
		_view = view;
	}


	public void Initialize()
	{
		var inputContext = _inputContextWrapper.InputContext;

		_keyboardId = Guid.NewGuid();
		_registry.AddDevice(_keyboardId, new DeviceInfo("Keyboard", "Keyboard"));

		foreach (var keyboard in inputContext.Keyboards)
		{
			keyboard.KeyDown += OnKeyDown;
			keyboard.KeyUp += OnKeyUp;
			keyboard.KeyChar += OnKeyChar;
		}

		_mouseId = Guid.NewGuid();
		_mousePointerId = Guid.NewGuid();
		_registry.AddDevice(_mouseId, new DeviceInfo("Mouse", "Mouse"));

		foreach (var mouse in inputContext.Mice)
		{
			mouse.MouseDown += OnMouseDown;
			mouse.MouseUp += OnMouseUp;
			mouse.MouseMove += OnMouseMove;
			mouse.Scroll += OnMouseScroll;
		}

		inputContext.ConnectionChanged += OnConnectionChanged;

		foreach (var joystick in inputContext.Joysticks)
		{
			RegisterJoystick(joystick);
		}

		_registry.SetSurfaceSize(ToVector(_view.FramebufferSize));
		_view.FramebufferResize += size => _registry.SetSurfaceSize(ToVector(size));
	}



	private void OnKeyDown(IKeyboard keyboard, Key key, int _) =>
		_registry.SetButton(_keyboardId, key.ToInputSlotId(), true);


	private void OnKeyUp(IKeyboard keyboard, Key key, int _) =>
		_registry.SetButton(_keyboardId, key.ToInputSlotId(), false);


	private void OnKeyChar(IKeyboard keyboard, char c)
	{
		if (char.IsHighSurrogate(c))
		{
			_pendingHighSurrogate = c;
			return;
		}

		if (char.IsLowSurrogate(c) && _pendingHighSurrogate is { } high)
		{
			_pendingHighSurrogate = null;
			_registry.CommitText($"{high}{c}");
			return;
		}

		_pendingHighSurrogate = null;
		_registry.CommitText(c.ToString());
	}


	private void OnMouseDown(IMouse mouse, MouseButton button) =>
		OnMouseButton(mouse, button, true);


	private void OnMouseUp(IMouse mouse, MouseButton button) =>
		OnMouseButton(mouse, button, false);


	private void OnMouseButton(IMouse mouse, MouseButton button, bool pressed)
	{
		var mapped = button.ToInputSlotId();
		_registry.SetButton(_mouseId, mapped, pressed);

		if (mapped == InputSlotId.MouseLeft)
		{
			_leftButtonDown = pressed;
			_registry.SetPointer(_mouseId, _mousePointerId, mouse.Position, pressed);
		}
	}


	private void OnMouseMove(IMouse mouse, Vector2 position) =>
		_registry.SetPointer(_mouseId, _mousePointerId, position, _leftButtonDown);


	private void OnMouseScroll(IMouse mouse, ScrollWheel scrollWheel) =>
		_registry.SetAxis(_mouseId, InputSlotId.MouseWheel, scrollWheel.Y);


	private void OnConnectionChanged(IInputDevice device, bool connected)
	{
		if (device is not IJoystick joystick) return;

		if (connected) RegisterJoystick(joystick);
		else UnregisterJoystick(joystick);
	}


	private void RegisterJoystick(IJoystick joystick)
	{
		var id = Guid.NewGuid();
		var token = _registry.AddDevice(
			id,
			new DeviceInfo($"Joystick {joystick.Index}", "Joystick"));

		void OnButtonDown(IJoystick _, Button button) =>
			_registry.SetButton(id, InputSlotId.JoystickButton(button.Index), true);

		void OnButtonUp(IJoystick _, Button button) =>
			_registry.SetButton(id, InputSlotId.JoystickButton(button.Index), false);

		void OnAxisMoved(IJoystick _, Axis axis) =>
			_registry.SetAxis(id, InputSlotId.JoystickAxis(axis.Index), axis.Position);

		joystick.ButtonDown += OnButtonDown;
		joystick.ButtonUp += OnButtonUp;
		joystick.AxisMoved += OnAxisMoved;

		_joysticks[joystick.Index] =
			new JoystickHandle(token, OnButtonDown, OnButtonUp, OnAxisMoved);
	}


	private void UnregisterJoystick(IJoystick joystick)
	{
		if (!_joysticks.Remove(joystick.Index, out var handle)) return;

		joystick.ButtonDown -= handle.ButtonDown;
		joystick.ButtonUp -= handle.ButtonUp;
		joystick.AxisMoved -= handle.AxisMoved;

		handle.Token.Dispose();
	}


	private static Vector2 ToVector(Vector2D<int> size) =>
		new(size.X, size.Y);



	private sealed class JoystickHandle(
		InputDeviceToken token,
		Action<IJoystick, Button> buttonDown,
		Action<IJoystick, Button> buttonUp,
		Action<IJoystick, Axis> axisMoved
	)
	{
		public InputDeviceToken Token { get; } = token;
		public Action<IJoystick, Button> ButtonDown { get; } = buttonDown;
		public Action<IJoystick, Button> ButtonUp { get; } = buttonUp;
		public Action<IJoystick, Axis> AxisMoved { get; } = axisMoved;
	}
}