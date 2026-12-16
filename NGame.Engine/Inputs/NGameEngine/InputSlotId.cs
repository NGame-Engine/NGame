#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// Identifies a button or axis on an input device. Well-known slots are
/// exposed as static members; sources can mint their own on the fly, for
/// example <c>new InputSlotId("vr.grip")</c>.
/// </summary>
public readonly struct InputSlotId : IEquatable<InputSlotId>
{
	public InputSlotId(string value)
	{
		ArgumentNullException.ThrowIfNull(value);
		Value = value;
	}


	public string Value { get; }


	// ----- Keyboard -------------------------------------------------------

	public static readonly InputSlotId KeyUnknown = new("key.Unknown");
	public static readonly InputSlotId KeySpace = new("key.Space");
	public static readonly InputSlotId KeyQuote = new("key.Quote");
	public static readonly InputSlotId KeyComma = new("key.Comma");
	public static readonly InputSlotId KeyHyphen = new("key.Hyphen");
	public static readonly InputSlotId KeyPeriod = new("key.Period");
	public static readonly InputSlotId KeySlash = new("key.Slash");
	public static readonly InputSlotId KeyDivide = new("key.Divide");
	public static readonly InputSlotId KeyMultiply = new("key.Multiply");
	public static readonly InputSlotId KeySubtract = new("key.Subtract");
	public static readonly InputSlotId KeyAdd = new("key.Add");
	public static readonly InputSlotId KeyNumber0 = new("key.Number0");
	public static readonly InputSlotId KeyNumber1 = new("key.Number1");
	public static readonly InputSlotId KeyNumber2 = new("key.Number2");
	public static readonly InputSlotId KeyNumber3 = new("key.Number3");
	public static readonly InputSlotId KeyNumber4 = new("key.Number4");
	public static readonly InputSlotId KeyNumber5 = new("key.Number5");
	public static readonly InputSlotId KeyNumber6 = new("key.Number6");
	public static readonly InputSlotId KeyNumber7 = new("key.Number7");
	public static readonly InputSlotId KeyNumber8 = new("key.Number8");
	public static readonly InputSlotId KeyNumber9 = new("key.Number9");
	public static readonly InputSlotId KeySemicolon = new("key.Semicolon");
	public static readonly InputSlotId KeyEqual = new("key.Equal");
	public static readonly InputSlotId KeyA = new("key.A");
	public static readonly InputSlotId KeyB = new("key.B");
	public static readonly InputSlotId KeyC = new("key.C");
	public static readonly InputSlotId KeyD = new("key.D");
	public static readonly InputSlotId KeyE = new("key.E");
	public static readonly InputSlotId KeyF = new("key.F");
	public static readonly InputSlotId KeyG = new("key.G");
	public static readonly InputSlotId KeyH = new("key.H");
	public static readonly InputSlotId KeyI = new("key.I");
	public static readonly InputSlotId KeyJ = new("key.J");
	public static readonly InputSlotId KeyK = new("key.K");
	public static readonly InputSlotId KeyL = new("key.L");
	public static readonly InputSlotId KeyM = new("key.M");
	public static readonly InputSlotId KeyN = new("key.N");
	public static readonly InputSlotId KeyO = new("key.O");
	public static readonly InputSlotId KeyP = new("key.P");
	public static readonly InputSlotId KeyQ = new("key.Q");
	public static readonly InputSlotId KeyR = new("key.R");
	public static readonly InputSlotId KeyS = new("key.S");
	public static readonly InputSlotId KeyT = new("key.T");
	public static readonly InputSlotId KeyU = new("key.U");
	public static readonly InputSlotId KeyV = new("key.V");
	public static readonly InputSlotId KeyW = new("key.W");
	public static readonly InputSlotId KeyX = new("key.X");
	public static readonly InputSlotId KeyY = new("key.Y");
	public static readonly InputSlotId KeyZ = new("key.Z");
	public static readonly InputSlotId KeyLeftBracket = new("key.LeftBracket");
	public static readonly InputSlotId KeyBackslash = new("key.Backslash");
	public static readonly InputSlotId KeyTilde = new("key.Tilde");
	public static readonly InputSlotId KeyRightBracket = new("key.RightBracket");
	public static readonly InputSlotId KeyGraveAccent = new("key.GraveAccent");
	public static readonly InputSlotId KeyEscape = new("key.Escape");
	public static readonly InputSlotId KeyEnter = new("key.Enter");
	public static readonly InputSlotId KeyTab = new("key.Tab");
	public static readonly InputSlotId KeyBackspace = new("key.Backspace");
	public static readonly InputSlotId KeyInsert = new("key.Insert");
	public static readonly InputSlotId KeyDelete = new("key.Delete");
	public static readonly InputSlotId KeyRight = new("key.Right");
	public static readonly InputSlotId KeyLeft = new("key.Left");
	public static readonly InputSlotId KeyDown = new("key.Down");
	public static readonly InputSlotId KeyUp = new("key.Up");
	public static readonly InputSlotId KeyPageUp = new("key.PageUp");
	public static readonly InputSlotId KeyPageDown = new("key.PageDown");
	public static readonly InputSlotId KeyHome = new("key.Home");
	public static readonly InputSlotId KeyEnd = new("key.End");
	public static readonly InputSlotId KeyPause = new("key.Pause");
	public static readonly InputSlotId KeyF1 = new("key.F1");
	public static readonly InputSlotId KeyF2 = new("key.F2");
	public static readonly InputSlotId KeyF3 = new("key.F3");
	public static readonly InputSlotId KeyF4 = new("key.F4");
	public static readonly InputSlotId KeyF5 = new("key.F5");
	public static readonly InputSlotId KeyF6 = new("key.F6");
	public static readonly InputSlotId KeyF7 = new("key.F7");
	public static readonly InputSlotId KeyF8 = new("key.F8");
	public static readonly InputSlotId KeyF9 = new("key.F9");
	public static readonly InputSlotId KeyF10 = new("key.F10");
	public static readonly InputSlotId KeyF11 = new("key.F11");
	public static readonly InputSlotId KeyF12 = new("key.F12");
	public static readonly InputSlotId KeyF13 = new("key.F13");
	public static readonly InputSlotId KeyF14 = new("key.F14");
	public static readonly InputSlotId KeyF15 = new("key.F15");
	public static readonly InputSlotId KeyNumpad0 = new("key.Numpad0");
	public static readonly InputSlotId KeyNumpad1 = new("key.Numpad1");
	public static readonly InputSlotId KeyNumpad2 = new("key.Numpad2");
	public static readonly InputSlotId KeyNumpad3 = new("key.Numpad3");
	public static readonly InputSlotId KeyNumpad4 = new("key.Numpad4");
	public static readonly InputSlotId KeyNumpad5 = new("key.Numpad5");
	public static readonly InputSlotId KeyNumpad6 = new("key.Numpad6");
	public static readonly InputSlotId KeyNumpad7 = new("key.Numpad7");
	public static readonly InputSlotId KeyNumpad8 = new("key.Numpad8");
	public static readonly InputSlotId KeyNumpad9 = new("key.Numpad9");
	public static readonly InputSlotId KeyShiftLeft = new("key.ShiftLeft");
	public static readonly InputSlotId KeyControlLeft = new("key.ControlLeft");
	public static readonly InputSlotId KeyAltLeft = new("key.AltLeft");
	public static readonly InputSlotId KeySystemLeft = new("key.SystemLeft");
	public static readonly InputSlotId KeyShiftRight = new("key.ShiftRight");
	public static readonly InputSlotId KeyControlRight = new("key.ControlRight");
	public static readonly InputSlotId KeyAltRight = new("key.AltRight");
	public static readonly InputSlotId KeySystemRight = new("key.SystemRight");
	public static readonly InputSlotId KeyMenu = new("key.Menu");


	// ----- Mouse ----------------------------------------------------------

	public static readonly InputSlotId MouseUnknown = new("mouse.Unknown");
	public static readonly InputSlotId MouseLeft = new("mouse.Left");
	public static readonly InputSlotId MouseRight = new("mouse.Right");
	public static readonly InputSlotId MouseMiddle = new("mouse.Middle");
	public static readonly InputSlotId MouseXButton1 = new("mouse.XButton1");
	public static readonly InputSlotId MouseXButton2 = new("mouse.XButton2");

	/// <summary>The vertical mouse wheel axis.</summary>
	public static readonly InputSlotId MouseWheel = new("mouse.wheel");


	// ----- Joystick -------------------------------------------------------

	/// <summary>A generic joystick button, addressed by raw index.</summary>
	public static InputSlotId JoystickButton(int index) =>
		new("joystick.button." + index);


	/// <summary>A generic joystick axis, addressed by raw index.</summary>
	public static InputSlotId JoystickAxis(int index) =>
		new("joystick.axis." + index);


	public override string ToString() =>
		Value;


	public bool Equals(InputSlotId other) =>
		StringComparer.Ordinal.Equals(Value, other.Value);


	public override bool Equals(object? obj) =>
		obj is InputSlotId other && Equals(other);


	public override int GetHashCode() =>
		StringComparer.Ordinal.GetHashCode(Value);


	public static bool operator ==(InputSlotId left, InputSlotId right) =>
		left.Equals(right);


	public static bool operator !=(InputSlotId left, InputSlotId right) =>
		!left.Equals(right);
}