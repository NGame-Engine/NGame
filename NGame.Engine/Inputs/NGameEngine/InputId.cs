#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// Identifies a button or axis on an input device. Well-known slots are
/// exposed as static members; sources can mint their own on the fly, for
/// example <c>new InputId("vr.grip")</c>.
/// </summary>
public readonly struct InputId : IEquatable<InputId>
{
	public InputId(string value)
	{
		ArgumentNullException.ThrowIfNull(value);
		Value = value;
	}


	public string Value { get; }


	// ----- Keyboard -------------------------------------------------------

	public static readonly InputId KeyUnknown = new("key.Unknown");
	public static readonly InputId KeySpace = new("key.Space");
	public static readonly InputId KeyQuote = new("key.Quote");
	public static readonly InputId KeyComma = new("key.Comma");
	public static readonly InputId KeyHyphen = new("key.Hyphen");
	public static readonly InputId KeyPeriod = new("key.Period");
	public static readonly InputId KeySlash = new("key.Slash");
	public static readonly InputId KeyDivide = new("key.Divide");
	public static readonly InputId KeyMultiply = new("key.Multiply");
	public static readonly InputId KeySubtract = new("key.Subtract");
	public static readonly InputId KeyAdd = new("key.Add");
	public static readonly InputId KeyNumber0 = new("key.Number0");
	public static readonly InputId KeyNumber1 = new("key.Number1");
	public static readonly InputId KeyNumber2 = new("key.Number2");
	public static readonly InputId KeyNumber3 = new("key.Number3");
	public static readonly InputId KeyNumber4 = new("key.Number4");
	public static readonly InputId KeyNumber5 = new("key.Number5");
	public static readonly InputId KeyNumber6 = new("key.Number6");
	public static readonly InputId KeyNumber7 = new("key.Number7");
	public static readonly InputId KeyNumber8 = new("key.Number8");
	public static readonly InputId KeyNumber9 = new("key.Number9");
	public static readonly InputId KeySemicolon = new("key.Semicolon");
	public static readonly InputId KeyEqual = new("key.Equal");
	public static readonly InputId KeyA = new("key.A");
	public static readonly InputId KeyB = new("key.B");
	public static readonly InputId KeyC = new("key.C");
	public static readonly InputId KeyD = new("key.D");
	public static readonly InputId KeyE = new("key.E");
	public static readonly InputId KeyF = new("key.F");
	public static readonly InputId KeyG = new("key.G");
	public static readonly InputId KeyH = new("key.H");
	public static readonly InputId KeyI = new("key.I");
	public static readonly InputId KeyJ = new("key.J");
	public static readonly InputId KeyK = new("key.K");
	public static readonly InputId KeyL = new("key.L");
	public static readonly InputId KeyM = new("key.M");
	public static readonly InputId KeyN = new("key.N");
	public static readonly InputId KeyO = new("key.O");
	public static readonly InputId KeyP = new("key.P");
	public static readonly InputId KeyQ = new("key.Q");
	public static readonly InputId KeyR = new("key.R");
	public static readonly InputId KeyS = new("key.S");
	public static readonly InputId KeyT = new("key.T");
	public static readonly InputId KeyU = new("key.U");
	public static readonly InputId KeyV = new("key.V");
	public static readonly InputId KeyW = new("key.W");
	public static readonly InputId KeyX = new("key.X");
	public static readonly InputId KeyY = new("key.Y");
	public static readonly InputId KeyZ = new("key.Z");
	public static readonly InputId KeyLeftBracket = new("key.LeftBracket");
	public static readonly InputId KeyBackslash = new("key.Backslash");
	public static readonly InputId KeyTilde = new("key.Tilde");
	public static readonly InputId KeyRightBracket = new("key.RightBracket");
	public static readonly InputId KeyGraveAccent = new("key.GraveAccent");
	public static readonly InputId KeyEscape = new("key.Escape");
	public static readonly InputId KeyEnter = new("key.Enter");
	public static readonly InputId KeyTab = new("key.Tab");
	public static readonly InputId KeyBackspace = new("key.Backspace");
	public static readonly InputId KeyInsert = new("key.Insert");
	public static readonly InputId KeyDelete = new("key.Delete");
	public static readonly InputId KeyRight = new("key.Right");
	public static readonly InputId KeyLeft = new("key.Left");
	public static readonly InputId KeyDown = new("key.Down");
	public static readonly InputId KeyUp = new("key.Up");
	public static readonly InputId KeyPageUp = new("key.PageUp");
	public static readonly InputId KeyPageDown = new("key.PageDown");
	public static readonly InputId KeyHome = new("key.Home");
	public static readonly InputId KeyEnd = new("key.End");
	public static readonly InputId KeyPause = new("key.Pause");
	public static readonly InputId KeyF1 = new("key.F1");
	public static readonly InputId KeyF2 = new("key.F2");
	public static readonly InputId KeyF3 = new("key.F3");
	public static readonly InputId KeyF4 = new("key.F4");
	public static readonly InputId KeyF5 = new("key.F5");
	public static readonly InputId KeyF6 = new("key.F6");
	public static readonly InputId KeyF7 = new("key.F7");
	public static readonly InputId KeyF8 = new("key.F8");
	public static readonly InputId KeyF9 = new("key.F9");
	public static readonly InputId KeyF10 = new("key.F10");
	public static readonly InputId KeyF11 = new("key.F11");
	public static readonly InputId KeyF12 = new("key.F12");
	public static readonly InputId KeyF13 = new("key.F13");
	public static readonly InputId KeyF14 = new("key.F14");
	public static readonly InputId KeyF15 = new("key.F15");
	public static readonly InputId KeyNumpad0 = new("key.Numpad0");
	public static readonly InputId KeyNumpad1 = new("key.Numpad1");
	public static readonly InputId KeyNumpad2 = new("key.Numpad2");
	public static readonly InputId KeyNumpad3 = new("key.Numpad3");
	public static readonly InputId KeyNumpad4 = new("key.Numpad4");
	public static readonly InputId KeyNumpad5 = new("key.Numpad5");
	public static readonly InputId KeyNumpad6 = new("key.Numpad6");
	public static readonly InputId KeyNumpad7 = new("key.Numpad7");
	public static readonly InputId KeyNumpad8 = new("key.Numpad8");
	public static readonly InputId KeyNumpad9 = new("key.Numpad9");
	public static readonly InputId KeyShiftLeft = new("key.ShiftLeft");
	public static readonly InputId KeyControlLeft = new("key.ControlLeft");
	public static readonly InputId KeyAltLeft = new("key.AltLeft");
	public static readonly InputId KeySystemLeft = new("key.SystemLeft");
	public static readonly InputId KeyShiftRight = new("key.ShiftRight");
	public static readonly InputId KeyControlRight = new("key.ControlRight");
	public static readonly InputId KeyAltRight = new("key.AltRight");
	public static readonly InputId KeySystemRight = new("key.SystemRight");
	public static readonly InputId KeyMenu = new("key.Menu");


	// ----- Mouse ----------------------------------------------------------

	public static readonly InputId MouseUnknown = new("mouse.Unknown");
	public static readonly InputId MouseLeft = new("mouse.Left");
	public static readonly InputId MouseRight = new("mouse.Right");
	public static readonly InputId MouseMiddle = new("mouse.Middle");
	public static readonly InputId MouseXButton1 = new("mouse.XButton1");
	public static readonly InputId MouseXButton2 = new("mouse.XButton2");

	/// <summary>The vertical mouse wheel axis.</summary>
	public static readonly InputId MouseWheel = new("mouse.wheel");


	// ----- Joystick -------------------------------------------------------

	/// <summary>A generic joystick button, addressed by raw index.</summary>
	public static InputId JoystickButton(int index) =>
		new("joystick.button." + index);


	/// <summary>A generic joystick axis, addressed by raw index.</summary>
	public static InputId JoystickAxis(int index) =>
		new("joystick.axis." + index);


	public override string ToString() =>
		Value;


	public bool Equals(InputId other) =>
		StringComparer.Ordinal.Equals(Value, other.Value);


	public override bool Equals(object? obj) =>
		obj is InputId other && Equals(other);


	public override int GetHashCode() =>
		StringComparer.Ordinal.GetHashCode(Value);


	public static bool operator ==(InputId left, InputId right) =>
		left.Equals(right);


	public static bool operator !=(InputId left, InputId right) =>
		!left.Equals(right);
}
