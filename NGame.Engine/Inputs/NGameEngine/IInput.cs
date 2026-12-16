using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// The current input state, available to scripts and plugins. Read it in your
/// update to inspect buttons, keys, axes, pointers, and incoming text. Values
/// are stable for one update and refreshed at the start of the next.
/// </summary>
public interface IInput
{
	/// <summary>The currently connected input devices.</summary>
	IReadOnlyList<InputDevice> Devices { get; }

	/// <summary>
	/// The active pointers, for example the mouse cursor or touch contacts.
	/// </summary>
	IReadOnlyList<PointerState> Pointers { get; }

	/// <summary>The size of the input surface in pixels, supplied by the platform.</summary>
	Vector2 SurfaceSize { get; }

	/// <summary>True when any connected device is holding the slot down.</summary>
	bool IsDown(InputSlotId slot);

	/// <summary>True while the device holds the slot down.</summary>
	bool IsDown(Guid deviceId, InputSlotId slot);

	/// <summary>True on the update where the slot changed from up to down.</summary>
	bool IsPressed(Guid deviceId, InputSlotId slot);

	/// <summary>True on the update where the slot changed from down to up.</summary>
	bool IsReleased(Guid deviceId, InputSlotId slot);

	/// <summary>The current value of the device's axis, or 0 when it has none.</summary>
	float GetAxis(Guid deviceId, InputSlotId slot);

	/// <summary>The buttons the device is holding down right now.</summary>
	IReadOnlySet<InputSlotId> GetHeld(Guid deviceId);

	/// <summary>The buttons that changed from up to down this update.</summary>
	IReadOnlySet<InputSlotId> GetPressed(Guid deviceId);

	/// <summary>The buttons that changed from down to up this update.</summary>
	IReadOnlySet<InputSlotId> GetReleased(Guid deviceId);

	/// <summary>True while a text input, for example a virtual keyboard, is open.</summary>
	bool IsTextInputVisible { get; }

	/// <summary>
	/// Asks the platform to show or hide its text input (for example a
	/// virtual keyboard). Fires <see cref="TextInputVisibilityRequested"/>.
	/// </summary>
	void SetTextInputVisible(bool visible);

	/// <summary>
	/// Raised when text is committed, for example on Enter or from a virtual
	/// keyboard.
	/// </summary>
	event Action<string>? TextCommitted;

	/// <summary>
	/// Raised while text is still being composed, for example by an input
	/// method editor.
	/// </summary>
	event Action<string, int>? TextComposition;

	/// <summary>Raised when the platform opens or closes its text input.</summary>
	event Action<bool>? TextInputVisibilityChanged;

	/// <summary>
	/// Raised when code asks the platform to show or hide its text input; the
	/// platform handles the request.
	/// </summary>
	event Action<bool>? TextInputVisibilityRequested;
}