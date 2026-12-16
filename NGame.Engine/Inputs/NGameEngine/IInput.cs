using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// Read-only, polled view of the current input snapshot. Scripts and plugins
/// read this once per update; buttons and axes reflect the current update.
/// </summary>
public interface IInput
{
	IReadOnlyList<InputDevice> Devices { get; }

	IReadOnlyList<PointerState> Pointers { get; }

	/// <summary>The surface size in pixels, supplied by the platform.</summary>
	Vector2 SurfaceSize { get; }

	/// <summary>True when any connected device holds the slot down.</summary>
	bool IsDown(InputSlotId slot);

	bool IsDown(Guid deviceId, InputSlotId slot);

	/// <summary>True the update the slot transitioned to down.</summary>
	bool IsPressed(Guid deviceId, InputSlotId slot);

	/// <summary>True the update the slot transitioned to up.</summary>
	bool IsReleased(Guid deviceId, InputSlotId slot);

	float GetAxis(Guid deviceId, InputSlotId slot);

	/// <summary>The buttons currently held down on the device.</summary>
	IReadOnlySet<InputSlotId> GetHeld(Guid deviceId);

	/// <summary>Buttons that transitioned to down this update.</summary>
	IReadOnlySet<InputSlotId> GetPressed(Guid deviceId);

	/// <summary>Buttons that transitioned to up this update.</summary>
	IReadOnlySet<InputSlotId> GetReleased(Guid deviceId);

	bool IsTextInputVisible { get; }

	/// <summary>
	/// Asks the platform to show or hide its text input (for example a virtual
	/// keyboard). Fires <see cref="TextInputVisibilityRequested"/>.
	/// </summary>
	void SetTextInputVisible(bool visible);

	event Action<string>? TextCommitted;

	event Action<string, int>? TextComposition;

	event Action<bool>? TextInputVisibilityChanged;

	event Action<bool>? TextInputVisibilityRequested;
}