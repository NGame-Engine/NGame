using System.Collections.Concurrent;
using System.Numerics;
using NGame.UpdateLoop;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



/// <summary>
/// Collects the state reported through <see cref="IInputRegistry"/> and makes
/// it available through <see cref="IInput"/>.
/// </summary>
public sealed class InputRegistry : IInputRegistry, IInput, IUpdateable
{
	private static readonly IReadOnlySet<InputId> EmptySlots = new HashSet<InputId>();

	private readonly ConcurrentQueue<InputCommand> _pending = new();

	private readonly Dictionary<Guid, DeviceState> _devices = [];
	private readonly List<InputDevice> _deviceList = [];

	private readonly Dictionary<Guid, PointerSlot> _pointers = [];
	private readonly List<PointerState> _pointerList = [];

	private Vector2 _surfaceSize;
	private bool _textInputVisible;


	public IReadOnlyList<InputDevice> Devices => _deviceList;
	public IReadOnlyList<PointerState> Pointers => _pointerList;
	public Vector2 SurfaceSize => _surfaceSize;
	public bool IsTextInputVisible => _textInputVisible;

	public event Action<string>? TextCommitted;
	public event Action<string, int>? TextComposition;
	public event Action<bool>? TextInputVisibilityChanged;
	public event Action<bool>? TextInputVisibilityRequested;


	public InputDeviceToken AddDevice(Guid id, DeviceInfo info)
	{
		_pending.Enqueue(new InputCommand(
			InputCommandKind.AddDevice,
			DeviceId: id,
			Info: info));

		return new InputDeviceToken(this, id);
	}


	internal void RemoveDevice(Guid id) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.RemoveDevice,
			DeviceId: id));


	public void SetButton(Guid deviceId, InputId slot, bool pressed) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.SetButton,
			DeviceId: deviceId,
			Slot: slot,
			Pressed: pressed));


	public void SetAxis(Guid deviceId, InputId slot, float value) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.SetAxis,
			DeviceId: deviceId,
			Slot: slot,
			Value: value));


	public void SetPointer(Guid deviceId, Guid pointerId, Vector2 position, bool down) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.SetPointer,
			DeviceId: deviceId,
			PointerId: pointerId,
			Position: position,
			Pressed: down));


	public void SetSurfaceSize(Vector2 size) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.SetSurfaceSize,
			Size: size));


	public void CommitText(string text) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.CommitText,
			Text: text));


	public void CommitComposition(string current, int caret) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.CommitComposition,
			Text: current,
			Caret: caret));


	public void ReportTextInputVisible(bool visible) =>
		_pending.Enqueue(new InputCommand(
			InputCommandKind.SetTextInputVisible,
			Pressed: visible));


	public void SetTextInputVisible(bool visible) =>
		TextInputVisibilityRequested?.Invoke(visible);


	public void Update()
	{
		ClearEdges();

		while (_pending.TryDequeue(out var command))
		{
			Apply(command);
		}

		RebuildPointerList();
	}


	public bool IsDown(InputId slot)
	{
		foreach (var device in _devices.Values)
		{
			if (device.HeldButtons.Contains(slot)) return true;
		}

		return false;
	}


	public bool IsDown(Guid deviceId, InputId slot) =>
		_devices.TryGetValue(deviceId, out var device) &&
		device.HeldButtons.Contains(slot);


	public bool IsPressed(Guid deviceId, InputId slot) =>
		_devices.TryGetValue(deviceId, out var device) &&
		device.PressedThisFrame.Contains(slot);


	public bool IsReleased(Guid deviceId, InputId slot) =>
		_devices.TryGetValue(deviceId, out var device) &&
		device.ReleasedThisFrame.Contains(slot);


	public float GetAxis(Guid deviceId, InputId slot) =>
		_devices.TryGetValue(deviceId, out var device) &&
		device.Axes.TryGetValue(slot, out var value)
			? value
			: 0f;


	public IReadOnlySet<InputId> GetHeld(Guid deviceId) =>
		_devices.TryGetValue(deviceId, out var device)
			? device.HeldButtons
			: EmptySlots;


	public IReadOnlySet<InputId> GetPressed(Guid deviceId) =>
		_devices.TryGetValue(deviceId, out var device)
			? device.PressedThisFrame
			: EmptySlots;


	public IReadOnlySet<InputId> GetReleased(Guid deviceId) =>
		_devices.TryGetValue(deviceId, out var device)
			? device.ReleasedThisFrame
			: EmptySlots;


	private void ClearEdges()
	{
		foreach (var device in _devices.Values)
		{
			device.PressedThisFrame.Clear();
			device.ReleasedThisFrame.Clear();
		}

		foreach (var pointer in _pointers.Values)
		{
			pointer.PressedThisFrame = false;
			pointer.ReleasedThisFrame = false;
		}
	}


	private void Apply(in InputCommand command)
	{
		switch (command.Kind)
		{
			case InputCommandKind.AddDevice:
				AddDeviceCore(command.DeviceId, command.Info!);
				break;

			case InputCommandKind.RemoveDevice:
				RemoveDeviceCore(command.DeviceId);
				break;

			case InputCommandKind.SetButton:
				SetButtonCore(command.DeviceId, command.Slot, command.Pressed);
				break;

			case InputCommandKind.SetAxis:
				SetAxisCore(command.DeviceId, command.Slot, command.Value);
				break;

			case InputCommandKind.SetPointer:
				SetPointerCore(
					command.DeviceId,
					command.PointerId,
					command.Position,
					command.Pressed);
				break;

			case InputCommandKind.SetSurfaceSize:
				_surfaceSize = command.Size;
				break;

			case InputCommandKind.CommitText:
				TextCommitted?.Invoke(command.Text!);
				break;

			case InputCommandKind.CommitComposition:
				TextComposition?.Invoke(command.Text!, command.Caret);
				break;

			case InputCommandKind.SetTextInputVisible:
				_textInputVisible = command.Pressed;
				TextInputVisibilityChanged?.Invoke(command.Pressed);
				break;
		}
	}


	private void AddDeviceCore(Guid id, DeviceInfo info)
	{
		if (_devices.TryGetValue(id, out var existing))
		{
			_deviceList.Remove(existing.Device);
		}

		var device = new InputDevice(id, info);
		_devices[id] = new DeviceState(device);
		_deviceList.Add(device);
	}


	private void RemoveDeviceCore(Guid id)
	{
		if (!_devices.Remove(id, out var deviceState)) return;

		_deviceList.Remove(deviceState.Device);

		foreach (var pointerId in _pointers
			.Where(pair => pair.Value.DeviceId == id)
			.Select(pair => pair.Key)
			.ToList())
		{
			_pointers.Remove(pointerId);
		}
	}


	private void SetButtonCore(Guid deviceId, InputId slot, bool pressed)
	{
		if (!_devices.TryGetValue(deviceId, out var device)) return;

		if (pressed)
		{
			if (!device.HeldButtons.Add(slot)) return;
			device.PressedThisFrame.Add(slot);
		}
		else
		{
			if (!device.HeldButtons.Remove(slot)) return;
			device.ReleasedThisFrame.Add(slot);
		}
	}


	private void SetAxisCore(Guid deviceId, InputId slot, float value)
	{
		if (!_devices.TryGetValue(deviceId, out var device)) return;
		device.Axes[slot] = value;
	}


	private void SetPointerCore(
		Guid deviceId,
		Guid pointerId,
		Vector2 position,
		bool down
	)
	{
		if (!_devices.ContainsKey(deviceId)) return;

		if (!_pointers.TryGetValue(pointerId, out var pointer))
		{
			pointer = new PointerSlot(pointerId, deviceId);
			_pointers[pointerId] = pointer;
		}

		var wasDown = pointer.IsDown;
		pointer.Position = position;
		pointer.IsDown = down;

		if (down && !wasDown) pointer.PressedThisFrame = true;
		if (!down && wasDown) pointer.ReleasedThisFrame = true;
	}


	private void RebuildPointerList()
	{
		_pointerList.Clear();

		foreach (var pointer in _pointers.Values)
		{
			_pointerList.Add(new PointerState(
				pointer.PointerId,
				pointer.DeviceId,
				pointer.Position,
				pointer.IsDown,
				pointer.PressedThisFrame,
				pointer.ReleasedThisFrame));
		}
	}



	private enum InputCommandKind
	{
		AddDevice,
		RemoveDevice,
		SetButton,
		SetAxis,
		SetPointer,
		SetSurfaceSize,
		CommitText,
		CommitComposition,
		SetTextInputVisible
	}



	private readonly record struct InputCommand(
		InputCommandKind Kind,
		Guid DeviceId = default,
		Guid PointerId = default,
		InputId Slot = default,
		bool Pressed = false,
		float Value = 0f,
		Vector2 Position = default,
		Vector2 Size = default,
		DeviceInfo? Info = null,
		string? Text = null,
		int Caret = 0
	);



	private sealed class DeviceState(InputDevice device)
	{
		public InputDevice Device { get; } = device;
		public HashSet<InputId> HeldButtons { get; } = [];
		public Dictionary<InputId, float> Axes { get; } = [];
		public HashSet<InputId> PressedThisFrame { get; } = [];
		public HashSet<InputId> ReleasedThisFrame { get; } = [];
	}



	private sealed class PointerSlot(Guid pointerId, Guid deviceId)
	{
		public Guid PointerId { get; } = pointerId;
		public Guid DeviceId { get; } = deviceId;
		public Vector2 Position { get; set; }
		public bool IsDown { get; set; }
		public bool PressedThisFrame { get; set; }
		public bool ReleasedThisFrame { get; set; }
	}
}
