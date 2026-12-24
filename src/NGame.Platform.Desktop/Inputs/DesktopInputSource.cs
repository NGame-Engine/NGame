using System.Numerics;
using NGame.Engine;
using NGame.Inputs;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Inputs;



internal sealed class DesktopInputSource(
	IInputRegistry registry,
	IInput input,
	InputContextWrapper inputContextWrapper,
	IView view
)
{
	private readonly Dictionary<int, JoystickHandle> _joysticks = [];

	private Guid _keyboardId;
	private Guid _mouseId;
	private Guid _mousePointerId;
	private bool _leftButtonDown;
	private char? _pendingHighSurrogate;


	public void Initialize()
	{
		var inputContext = inputContextWrapper.InputContext;

		_keyboardId = Guid.NewGuid();
		registry.AddDevice(_keyboardId, new DeviceInfo("Keyboard", "Keyboard"));

		foreach (var keyboard in inputContext.Keyboards)
		{
			keyboard.KeyDown += OnKeyDown;
			keyboard.KeyUp += OnKeyUp;
			keyboard.KeyChar += OnKeyChar;
		}

		_mouseId = Guid.NewGuid();
		_mousePointerId = Guid.NewGuid();
		registry.AddDevice(_mouseId, new DeviceInfo("Mouse", "Mouse"));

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

		registry.SetSurfaceSize(ToVector(view.FramebufferSize));
		view.FramebufferResize += size => registry.SetSurfaceSize(ToVector(size));

		input.CursorRequested += SetCursor;
		SetCursor(input.Cursor);
	}


	private void SetCursor(CursorStyle cursorStyle)
	{
		var mouse = inputContextWrapper.InputContext.Mice.FirstOrDefault();
		if (mouse == null) return;

		if (cursorStyle == CursorStyle.None)
		{
			mouse.Cursor.CursorMode = CursorMode.Hidden;
			return;
		}

		mouse.Cursor.CursorMode = CursorMode.Normal;
		mouse.Cursor.StandardCursor = cursorStyle switch
		{
			CursorStyle.Arrow => StandardCursor.Arrow,
			CursorStyle.IBeam => StandardCursor.IBeam,
			CursorStyle.Wait => StandardCursor.Wait,
			CursorStyle.Crosshair => StandardCursor.Crosshair,
			CursorStyle.WaitArrow => StandardCursor.WaitArrow,
			CursorStyle.ResizeNWSE => StandardCursor.NwseResize,
			CursorStyle.ResizeNESW => StandardCursor.NeswResize,
			CursorStyle.ResizeEW => StandardCursor.HResize,
			CursorStyle.ResizeNS => StandardCursor.VResize,
			CursorStyle.Move => StandardCursor.ResizeAll,
			CursorStyle.NotAllowed => StandardCursor.NotAllowed,
			CursorStyle.Hand => StandardCursor.Hand,
			_ => throw new ArgumentOutOfRangeException(
				nameof(cursorStyle),
				cursorStyle,
				null
			),
		};
	}


	private void OnKeyDown(IKeyboard keyboard, Key key, int _) =>
		registry.SetButton(_keyboardId, key.ToInputSlotId(), true);


	private void OnKeyUp(IKeyboard keyboard, Key key, int _) =>
		registry.SetButton(_keyboardId, key.ToInputSlotId(), false);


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
			registry.CommitText($"{high}{c}");
			return;
		}

		_pendingHighSurrogate = null;
		registry.CommitText(c.ToString());
	}


	private void OnMouseDown(IMouse mouse, MouseButton button) =>
		OnMouseButton(mouse, button, true);


	private void OnMouseUp(IMouse mouse, MouseButton button) =>
		OnMouseButton(mouse, button, false);


	private void OnMouseButton(IMouse mouse, MouseButton button, bool pressed)
	{
		var mapped = button.ToInputSlotId();
		registry.SetButton(_mouseId, mapped, pressed);

		if (mapped != InputId.MouseLeft) return;

		_leftButtonDown = pressed;
		registry.SetPointer(_mouseId, _mousePointerId, mouse.Position, pressed);
	}


	private void OnMouseMove(IMouse mouse, Vector2 position) =>
		registry.SetPointer(_mouseId, _mousePointerId, position, _leftButtonDown);


	private void OnMouseScroll(IMouse mouse, ScrollWheel scrollWheel) =>
		registry.SetAxis(_mouseId, InputId.MouseWheel, scrollWheel.Y);


	private void OnConnectionChanged(IInputDevice device, bool connected)
	{
		if (device is not IJoystick joystick) return;

		if (connected) RegisterJoystick(joystick);
		else UnregisterJoystick(joystick);
	}


	private void RegisterJoystick(IJoystick joystick)
	{
		var id = Guid.NewGuid();
		var token = registry.AddDevice(
			id,
			new DeviceInfo($"Joystick {joystick.Index}", "Joystick"));

		void OnButtonDown(IJoystick _, Button button) =>
			registry.SetButton(id, InputId.JoystickButton(button.Index), true);

		void OnButtonUp(IJoystick _, Button button) =>
			registry.SetButton(id, InputId.JoystickButton(button.Index), false);

		void OnAxisMoved(IJoystick _, Axis axis) =>
			registry.SetAxis(id, InputId.JoystickAxis(axis.Index), axis.Position);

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
		IInputDeviceToken token,
		Action<IJoystick, Button> buttonDown,
		Action<IJoystick, Button> buttonUp,
		Action<IJoystick, Axis> axisMoved
	)
	{
		public IInputDeviceToken Token { get; } = token;
		public Action<IJoystick, Button> ButtonDown { get; } = buttonDown;
		public Action<IJoystick, Button> ButtonUp { get; } = buttonUp;
		public Action<IJoystick, Axis> AxisMoved { get; } = axisMoved;
	}
}
