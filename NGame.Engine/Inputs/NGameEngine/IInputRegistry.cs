using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// The way to provide input to the engine. Platform adapters and plugins use
/// this to register devices and report their buttons, axes, pointers, and
/// text. Changes take effect on the next update.
/// </summary>
public interface IInputRegistry
{
	/// <summary>
	/// Registers a device and returns a handle that unregisters it on dispose.
	/// </summary>
	InputDeviceToken AddDevice(Guid id, DeviceInfo info);

	/// <summary>
	/// Reports that the device's button changed to the given down state.
	/// </summary>
	void SetButton(Guid deviceId, InputSlotId slot, bool pressed);

	/// <summary>Reports the current value of the device's axis.</summary>
	void SetAxis(Guid deviceId, InputSlotId slot, float value);

	/// <summary>Reports the pointer's position and whether it is down.</summary>
	void SetPointer(Guid deviceId, Guid pointerId, Vector2 position, bool down);

	/// <summary>Reports the size of the input surface in pixels.</summary>
	void SetSurfaceSize(Vector2 size);

	/// <summary>
	/// Reports committed text, for example on Enter or from a virtual keyboard.
	/// </summary>
	void CommitText(string text);

	/// <summary>
	/// Reports text that is still being composed, for example by an input
	/// method editor.
	/// </summary>
	void CommitComposition(string current, int caret);

	/// <summary>Reports that the platform's text input opened or closed.</summary>
	void ReportTextInputVisible(bool visible);
}