#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// Well-known input slot ids and factories for the shipped device kinds.
/// Sources can mint their own ids with <c>new InputSlotId("...")</c>.
/// </summary>
public static class InputSlots
{
	/// <summary>A physical keyboard key.</summary>
	public static InputSlotId Key(KeyCode keyCode) =>
		new("key." + keyCode);


	/// <summary>A mouse button.</summary>
	public static InputSlotId Mouse(MouseButton button) =>
		new("mouse." + button);


	/// <summary>The vertical mouse wheel axis.</summary>
	public static readonly InputSlotId MouseWheel = new("mouse.wheel");


	/// <summary>A generic joystick button, addressed by raw index.</summary>
	public static InputSlotId JoystickButton(int index) =>
		new("joystick.button." + index);


	/// <summary>A generic joystick axis, addressed by raw index.</summary>
	public static InputSlotId JoystickAxis(int index) =>
		new("joystick.axis." + index);
}