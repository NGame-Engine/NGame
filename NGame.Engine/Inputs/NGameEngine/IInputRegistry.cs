using System.Numerics;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// The layer-2 input source seam. Platform adapters and plugins push device,
/// pointer, text, and surface state into the engine through this. Changes are
/// applied once per update, before gameplay runs.
/// </summary>
public interface IInputRegistry
{
	/// <summary>
	/// Registers a device and returns a handle that unregisters it on dispose.
	/// </summary>
	InputDeviceToken AddDevice(Guid id, DeviceInfo info);

	void SetButton(Guid deviceId, InputSlotId slot, bool pressed);

	void SetAxis(Guid deviceId, InputSlotId slot, float value);

	void SetPointer(Guid deviceId, Guid pointerId, Vector2 position, bool down);

	void SetSurfaceSize(Vector2 size);

	void CommitText(string text);

	void CommitComposition(string current, int caret);

	void ReportTextInputVisible(bool visible);
}