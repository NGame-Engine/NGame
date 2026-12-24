using System.Numerics;
using AwesomeAssertions;
using NGame.Inputs;

namespace NGame.Engine.Tests.Inputs;



public class InputRegistryTests
{
	private readonly InputRegistry _inputRegistry = new();
	private IInput Input => _inputRegistry;
	private IInputRegistry Registry => _inputRegistry;


	[Fact]
	public void AddDevice_AfterUpdate_ExposesDevice()
	{
		var id = Guid.NewGuid();
		var token = Registry.AddDevice(id, new DeviceInfo("Pad", "Gamepad"));

		Input.Devices.Should().BeEmpty();

		_inputRegistry.Update();

		Input.Devices.Should().ContainSingle().Which.Id.Should().Be(id);
		token.Id.Should().Be(id);
	}


	[Fact]
	public void SetButtonDown_SetsHeldAndPressedEdge()
	{
		var id = Guid.NewGuid();
		var slot = InputId.KeyA;
		Registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		Registry.SetButton(id, slot, true);
		_inputRegistry.Update();

		Input.IsDown(id, slot).Should().BeTrue();
		Input.IsPressed(id, slot).Should().BeTrue();
		Input.IsReleased(id, slot).Should().BeFalse();
	}


	[Fact]
	public void PressedEdge_IsClearedOnNextUpdate()
	{
		var id = Guid.NewGuid();
		var slot = InputId.KeyA;
		Registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		Registry.SetButton(id, slot, true);
		_inputRegistry.Update();
		_inputRegistry.Update();

		Input.IsDown(id, slot).Should().BeTrue();
		Input.IsPressed(id, slot).Should().BeFalse();
	}


	[Fact]
	public void SetButtonUp_AfterDown_SetsReleasedEdge()
	{
		var id = Guid.NewGuid();
		var slot = InputId.KeyA;
		Registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		Registry.SetButton(id, slot, true);
		_inputRegistry.Update();
		_inputRegistry.Update();

		Registry.SetButton(id, slot, false);
		_inputRegistry.Update();

		Input.IsDown(id, slot).Should().BeFalse();
		Input.IsReleased(id, slot).Should().BeTrue();
		Input.IsPressed(id, slot).Should().BeFalse();
	}


	[Fact]
	public void FastTap_PreservesBothEdges()
	{
		var id = Guid.NewGuid();
		var slot = InputId.KeyA;
		Registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		Registry.SetButton(id, slot, true);
		Registry.SetButton(id, slot, false);
		_inputRegistry.Update();

		Input.IsDown(id, slot).Should().BeFalse();
		Input.IsPressed(id, slot).Should().BeTrue();
		Input.IsReleased(id, slot).Should().BeTrue();
	}


	[Fact]
	public void IsDown_WithoutDevice_IsTrueWhenAnyDeviceHoldsSlot()
	{
		var slot = InputId.KeyA;
		var first = Guid.NewGuid();
		var second = Guid.NewGuid();
		Registry.AddDevice(first, new DeviceInfo("Keyboard", "Keyboard"));
		Registry.AddDevice(second, new DeviceInfo("Pad", "Gamepad"));

		Registry.SetButton(second, slot, true);
		_inputRegistry.Update();

		Input.IsDown(slot).Should().BeTrue();
	}


	[Fact]
	public void SetAxis_StoresAndGetAxis_ReadsValue()
	{
		var id = Guid.NewGuid();
		var slot = InputId.JoystickAxis(0);
		Registry.AddDevice(id, new DeviceInfo("Joystick 0", "Joystick"));

		Registry.SetAxis(id, slot, 0.5f);
		_inputRegistry.Update();

		Input.GetAxis(id, slot).Should().BeApproximately(0.5f, 0.0001f);
	}


	[Fact]
	public void SetPointer_StoresPointerState()
	{
		var deviceId = Guid.NewGuid();
		var pointerId = Guid.NewGuid();
		Registry.AddDevice(deviceId, new DeviceInfo("Mouse", "Mouse"));

		Registry.SetPointer(deviceId, pointerId, new Vector2(12, 34), false);
		_inputRegistry.Update();

		Input.Pointers.Should().ContainSingle();

		var pointer = Input.Pointers[0];
		pointer.PointerId.Should().Be(pointerId);
		pointer.DeviceId.Should().Be(deviceId);
		pointer.Position.Should().Be(new Vector2(12, 34));
		pointer.IsDown.Should().BeFalse();
	}


	[Fact]
	public void SetPointer_DownAndUp_SetsEdges()
	{
		var deviceId = Guid.NewGuid();
		var pointerId = Guid.NewGuid();
		Registry.AddDevice(deviceId, new DeviceInfo("Mouse", "Mouse"));

		Registry.SetPointer(deviceId, pointerId, new Vector2(0, 0), true);
		_inputRegistry.Update();

		Input.Pointers[0].IsPressed.Should().BeTrue();
		Input.Pointers[0].IsDown.Should().BeTrue();

		_inputRegistry.Update();
		Registry.SetPointer(deviceId, pointerId, new Vector2(1, 1), false);
		_inputRegistry.Update();

		Input.Pointers[0].IsReleased.Should().BeTrue();
		Input.Pointers[0].IsDown.Should().BeFalse();
	}


	[Fact]
	public void DisposeToken_RemovesDevice()
	{
		var id = Guid.NewGuid();
		var token = Registry.AddDevice(id, new DeviceInfo("Pad", "Gamepad"));
		_inputRegistry.Update();

		token.Dispose();
		_inputRegistry.Update();

		Input.Devices.Should().BeEmpty();
	}


	[Fact]
	public void CommitText_RaisesTextCommittedOnUpdate()
	{
		string? committed = null;
		Input.TextCommitted += text => committed = text;

		Registry.CommitText("hello");
		committed.Should().BeNull();

		_inputRegistry.Update();

		committed.Should().Be("hello");
	}


	[Fact]
	public void ReportTextInputVisible_UpdatesStateAndRaisesEvent()
	{
		bool? changed = null;
		Input.TextInputVisibilityChanged += visible => changed = visible;

		Registry.ReportTextInputVisible(true);
		_inputRegistry.Update();

		Input.IsTextInputVisible.Should().BeTrue();
		changed.Should().BeTrue();
	}


	[Fact]
	public void SetSurfaceSize_UpdatesSurfaceSize()
	{
		Registry.SetSurfaceSize(new Vector2(1280, 720));
		_inputRegistry.Update();

		Input.SurfaceSize.Should().Be(new Vector2(1280, 720));
	}


	[Fact]
	public void SetTextInputVisible_RaisesRequestEvent()
	{
		bool? requested = null;
		Input.TextInputVisibilityRequested += visible => requested = visible;

		Input.SetTextInputVisible(true);

		requested.Should().BeTrue();
	}


	[Fact]
	public void WriteToUnknownDevice_IsIgnored()
	{
		Registry.SetButton(Guid.NewGuid(), InputId.KeyA, true);
		_inputRegistry.Update();

		Input.Devices.Should().BeEmpty();
	}


	[Fact]
	public void GetPressed_ReturnsSlotsPressedThisUpdate()
	{
		var id = Guid.NewGuid();
		var slot = InputId.KeyA;
		Registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		Registry.SetButton(id, slot, true);
		_inputRegistry.Update();

		Input.GetPressed(id).Should().ContainSingle().Which.Should().Be(slot);
		Input.GetHeld(id).Should().Contain(slot);
		Input.GetReleased(id).Should().BeEmpty();

		_inputRegistry.Update();

		Input.GetPressed(id).Should().BeEmpty();
		Input.GetHeld(id).Should().Contain(slot);
	}


	[Fact]
	public void GetReleased_ReturnsSlotsReleasedThisUpdate()
	{
		var id = Guid.NewGuid();
		var slot = InputId.KeyA;
		Registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		Registry.SetButton(id, slot, true);
		_inputRegistry.Update();
		_inputRegistry.Update();

		Registry.SetButton(id, slot, false);
		_inputRegistry.Update();

		Input.GetReleased(id).Should().ContainSingle().Which.Should().Be(slot);
		Input.GetHeld(id).Should().BeEmpty();
	}


	[Fact]
	public void SlotQueries_ForUnknownDevice_ReturnEmpty()
	{
		Input.GetPressed(Guid.NewGuid()).Should().BeEmpty();
		Input.GetReleased(Guid.NewGuid()).Should().BeEmpty();
		Input.GetHeld(Guid.NewGuid()).Should().BeEmpty();
	}


	[Fact]
	public void AnyKey_IsDetectedThroughDeviceKindFilter()
	{
		var keyboard = Guid.NewGuid();
		var gamepad = Guid.NewGuid();
		Registry.AddDevice(keyboard, new DeviceInfo("Keyboard", "Keyboard"));
		Registry.AddDevice(gamepad, new DeviceInfo("Pad", "Gamepad"));

		Registry.SetButton(gamepad, InputId.KeyA, true);
		_inputRegistry.Update();

		var keyPressedOnKeyboard = Input.Devices
			.Where(d => d.Info.Kind == "Keyboard")
			.Any(d => Input.GetPressed(d.Id).Count > 0);

		keyPressedOnKeyboard.Should().BeFalse();

		Registry.SetButton(keyboard, InputId.KeySpace, true);
		_inputRegistry.Update();

		keyPressedOnKeyboard = Input.Devices
			.Where(d => d.Info.Kind == "Keyboard")
			.Any(d => Input.GetPressed(d.Id).Count > 0);

		keyPressedOnKeyboard.Should().BeTrue();
	}


	[Fact]
	public void SetCursor_UpdatesCursorAndRaisesRequest()
	{
		CursorStyle? requested = null;
		Input.CursorRequested += cursor => requested = cursor;

		Input.SetCursor(CursorStyle.Hand);

		Input.Cursor.Should().Be(CursorStyle.Hand);
		requested.Should().Be(CursorStyle.Hand);
	}
}
