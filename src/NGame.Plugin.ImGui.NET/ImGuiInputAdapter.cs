using System.Collections.Concurrent;
using System.Numerics;
using System.Text;
using ImGuiNET;
using NGame.Engine;
using ImGuiApi = ImGuiNET.ImGui;

namespace NGame.Plugin.ImGui.NET;



internal sealed class ImGuiInputAdapter : IDisposable
{
	private static readonly (ImGuiKey Key, InputId Id)[] KeyBindings =
	[
			(ImGuiKey.Tab, InputId.KeyTab),
				(ImGuiKey.LeftArrow, InputId.KeyLeft),
				(ImGuiKey.RightArrow, InputId.KeyRight),
				(ImGuiKey.UpArrow, InputId.KeyUp),
				(ImGuiKey.DownArrow, InputId.KeyDown),
				(ImGuiKey.PageUp, InputId.KeyPageUp),
				(ImGuiKey.PageDown, InputId.KeyPageDown),
				(ImGuiKey.Home, InputId.KeyHome),
				(ImGuiKey.End, InputId.KeyEnd),
				(ImGuiKey.Insert, InputId.KeyInsert),
				(ImGuiKey.Delete, InputId.KeyDelete),
				(ImGuiKey.Backspace, InputId.KeyBackspace),
				(ImGuiKey.Space, InputId.KeySpace),
				(ImGuiKey.Enter, InputId.KeyEnter),
				(ImGuiKey.Escape, InputId.KeyEscape),
				(ImGuiKey.LeftCtrl, InputId.KeyControlLeft),
				(ImGuiKey.LeftShift, InputId.KeyShiftLeft),
				(ImGuiKey.LeftAlt, InputId.KeyAltLeft),
				(ImGuiKey.LeftSuper, InputId.KeySystemLeft),
				(ImGuiKey.RightCtrl, InputId.KeyControlRight),
				(ImGuiKey.RightShift, InputId.KeyShiftRight),
				(ImGuiKey.RightAlt, InputId.KeyAltRight),
				(ImGuiKey.RightSuper, InputId.KeySystemRight),
				(ImGuiKey.Menu, InputId.KeyMenu),
				(ImGuiKey._0, InputId.KeyNumber0),
				(ImGuiKey._1, InputId.KeyNumber1),
				(ImGuiKey._2, InputId.KeyNumber2),
				(ImGuiKey._3, InputId.KeyNumber3),
				(ImGuiKey._4, InputId.KeyNumber4),
				(ImGuiKey._5, InputId.KeyNumber5),
				(ImGuiKey._6, InputId.KeyNumber6),
				(ImGuiKey._7, InputId.KeyNumber7),
				(ImGuiKey._8, InputId.KeyNumber8),
				(ImGuiKey._9, InputId.KeyNumber9),
				(ImGuiKey.A, InputId.KeyA),
				(ImGuiKey.B, InputId.KeyB),
				(ImGuiKey.C, InputId.KeyC),
				(ImGuiKey.D, InputId.KeyD),
				(ImGuiKey.E, InputId.KeyE),
				(ImGuiKey.F, InputId.KeyF),
				(ImGuiKey.G, InputId.KeyG),
				(ImGuiKey.H, InputId.KeyH),
				(ImGuiKey.I, InputId.KeyI),
				(ImGuiKey.J, InputId.KeyJ),
				(ImGuiKey.K, InputId.KeyK),
				(ImGuiKey.L, InputId.KeyL),
				(ImGuiKey.M, InputId.KeyM),
				(ImGuiKey.N, InputId.KeyN),
				(ImGuiKey.O, InputId.KeyO),
				(ImGuiKey.P, InputId.KeyP),
				(ImGuiKey.Q, InputId.KeyQ),
				(ImGuiKey.R, InputId.KeyR),
				(ImGuiKey.S, InputId.KeyS),
				(ImGuiKey.T, InputId.KeyT),
				(ImGuiKey.U, InputId.KeyU),
				(ImGuiKey.V, InputId.KeyV),
				(ImGuiKey.W, InputId.KeyW),
				(ImGuiKey.X, InputId.KeyX),
				(ImGuiKey.Y, InputId.KeyY),
				(ImGuiKey.Z, InputId.KeyZ),
				(ImGuiKey.F1, InputId.KeyF1),
				(ImGuiKey.F2, InputId.KeyF2),
				(ImGuiKey.F3, InputId.KeyF3),
				(ImGuiKey.F4, InputId.KeyF4),
				(ImGuiKey.F5, InputId.KeyF5),
				(ImGuiKey.F6, InputId.KeyF6),
				(ImGuiKey.F7, InputId.KeyF7),
				(ImGuiKey.F8, InputId.KeyF8),
				(ImGuiKey.F9, InputId.KeyF9),
				(ImGuiKey.F10, InputId.KeyF10),
				(ImGuiKey.F11, InputId.KeyF11),
				(ImGuiKey.F12, InputId.KeyF12),
				(ImGuiKey.F13, InputId.KeyF13),
				(ImGuiKey.F14, InputId.KeyF14),
				(ImGuiKey.F15, InputId.KeyF15),
				(ImGuiKey.Apostrophe, InputId.KeyQuote),
				(ImGuiKey.Comma, InputId.KeyComma),
				(ImGuiKey.Minus, InputId.KeyHyphen),
				(ImGuiKey.Period, InputId.KeyPeriod),
				(ImGuiKey.Slash, InputId.KeySlash),
				(ImGuiKey.Semicolon, InputId.KeySemicolon),
				(ImGuiKey.Equal, InputId.KeyEqual),
				(ImGuiKey.LeftBracket, InputId.KeyLeftBracket),
				(ImGuiKey.Backslash, InputId.KeyBackslash),
				(ImGuiKey.RightBracket, InputId.KeyRightBracket),
				(ImGuiKey.GraveAccent, InputId.KeyGraveAccent),
				(ImGuiKey.Pause, InputId.KeyPause),
				(ImGuiKey.Keypad0, InputId.KeyNumpad0),
				(ImGuiKey.Keypad1, InputId.KeyNumpad1),
				(ImGuiKey.Keypad2, InputId.KeyNumpad2),
				(ImGuiKey.Keypad3, InputId.KeyNumpad3),
				(ImGuiKey.Keypad4, InputId.KeyNumpad4),
				(ImGuiKey.Keypad5, InputId.KeyNumpad5),
				(ImGuiKey.Keypad6, InputId.KeyNumpad6),
				(ImGuiKey.Keypad7, InputId.KeyNumpad7),
				(ImGuiKey.Keypad8, InputId.KeyNumpad8),
				(ImGuiKey.Keypad9, InputId.KeyNumpad9),
				(ImGuiKey.KeypadDecimal, InputId.KeyPeriod),
				(ImGuiKey.KeypadDivide, InputId.KeyDivide),
				(ImGuiKey.KeypadMultiply, InputId.KeyMultiply),
				(ImGuiKey.KeypadSubtract, InputId.KeySubtract),
				(ImGuiKey.KeypadAdd, InputId.KeyAdd),
				(ImGuiKey.KeypadEnter, InputId.KeyEnter),
				(ImGuiKey.KeypadEqual, InputId.KeyEqual),
		];

	private readonly IInput _input;
	private readonly ConcurrentQueue<uint> _textQueue = new();
	private readonly Dictionary<ImGuiKey, bool> _keyStates = [];
	private readonly bool[] _mouseButtonStates = new bool[3];
	private float _lastWheel;
	private CursorStyle _lastCursor = CursorStyle.Arrow;
	private bool _hasCursor;


	public ImGuiInputAdapter(IInput input)
	{
		_input = input;
		_input.TextCommitted += OnTextCommitted;
	}


	public void Update(ImGuiIOPtr io)
	{
		var mouseDevice = FindDevice("Mouse");
		var keyboardDevice = FindDevice("Keyboard");

		UpdateMouse(io, mouseDevice);
		UpdateKeys(io, keyboardDevice);

		while (_textQueue.TryDequeue(out var character))
		{
			io.AddInputCharacter(character);
		}
	}


	public void UpdateCursor()
	{
		var cursor = ImGuiApi.GetMouseCursor() switch
		{
			ImGuiMouseCursor.Arrow => CursorStyle.Arrow,
			ImGuiMouseCursor.TextInput => CursorStyle.IBeam,
			ImGuiMouseCursor.ResizeAll => CursorStyle.Move,
			ImGuiMouseCursor.ResizeNS => CursorStyle.ResizeNS,
			ImGuiMouseCursor.ResizeEW => CursorStyle.ResizeEW,
			ImGuiMouseCursor.ResizeNESW => CursorStyle.ResizeNESW,
			ImGuiMouseCursor.ResizeNWSE => CursorStyle.ResizeNWSE,
			ImGuiMouseCursor.Hand => CursorStyle.Hand,
			ImGuiMouseCursor.NotAllowed => CursorStyle.NotAllowed,
			ImGuiMouseCursor.None => CursorStyle.None,
			_ => CursorStyle.Arrow,
		};

		if (_hasCursor && cursor == _lastCursor) return;

		_hasCursor = true;
		_lastCursor = cursor;
		_input.SetCursor(cursor);
	}


	public void Dispose()
	{
		_input.TextCommitted -= OnTextCommitted;
	}


	private InputDevice? FindDevice(string kind) =>
			_input.Devices.FirstOrDefault(device => device.Info.Kind == kind);


	private void UpdateMouse(ImGuiIOPtr io, InputDevice? mouseDevice)
	{
		if (mouseDevice != null)
		{
			var pointer = _input
					.Pointers
					.FirstOrDefault(candidate => candidate.DeviceId == mouseDevice.Id);
			if (pointer.DeviceId == Guid.Empty)
			{
				io.AddMousePosEvent(-float.MaxValue, -float.MaxValue);
			}
			else
			{
				io.AddMousePosEvent(pointer.Position.X, pointer.Position.Y);
			}

			SetMouseButton(
					io,
					0,
					_input.IsDown(mouseDevice.Id, InputId.MouseLeft)
			);
			SetMouseButton(
					io,
					1,
					_input.IsDown(mouseDevice.Id, InputId.MouseRight)
			);
			SetMouseButton(
					io,
					2,
					_input.IsDown(mouseDevice.Id, InputId.MouseMiddle)
			);

			var wheel = _input.GetAxis(mouseDevice.Id, InputId.MouseWheel);
			if (wheel != 0f && wheel != _lastWheel)
			{
				io.AddMouseWheelEvent(0f, wheel);
			}

			_lastWheel = wheel;
		}
		else
		{
			io.AddMousePosEvent(-float.MaxValue, -float.MaxValue);
			SetMouseButton(io, 0, false);
			SetMouseButton(io, 1, false);
			SetMouseButton(io, 2, false);
		}
	}


	private void SetMouseButton(ImGuiIOPtr io, int button, bool isDown)
	{
		if (_mouseButtonStates[button] == isDown) return;
		_mouseButtonStates[button] = isDown;
		io.AddMouseButtonEvent(button, isDown);
	}


	private void UpdateKeys(ImGuiIOPtr io, InputDevice? keyboardDevice)
	{
		foreach (var (key, inputId) in KeyBindings)
		{
			var isDown = keyboardDevice != null &&
					_input.IsDown(keyboardDevice.Id, inputId);

			if (
					_keyStates.TryGetValue(key, out var wasDown) &&
					wasDown == isDown
			)
			{
				continue;
			}

			_keyStates[key] = isDown;
			io.AddKeyEvent(key, isDown);
		}

		if (keyboardDevice == null)
		{
			io.KeyCtrl = false;
			io.KeyShift = false;
			io.KeyAlt = false;
			io.KeySuper = false;
			return;
		}

		io.KeyCtrl = _input.IsDown(keyboardDevice.Id, InputId.KeyControlLeft) ||
				_input.IsDown(keyboardDevice.Id, InputId.KeyControlRight);
		io.KeyShift = _input.IsDown(keyboardDevice.Id, InputId.KeyShiftLeft) ||
				_input.IsDown(keyboardDevice.Id, InputId.KeyShiftRight);
		io.KeyAlt = _input.IsDown(keyboardDevice.Id, InputId.KeyAltLeft) ||
				_input.IsDown(keyboardDevice.Id, InputId.KeyAltRight);
		io.KeySuper = _input.IsDown(keyboardDevice.Id, InputId.KeySystemLeft) ||
				_input.IsDown(keyboardDevice.Id, InputId.KeySystemRight);
	}


	private void OnTextCommitted(string text)
	{
		foreach (var rune in text.EnumerateRunes())
		{
			_textQueue.Enqueue((uint)rune.Value);
		}
	}
}
