using System.Numerics;
using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Engine.Tests.Inputs;



public class InputRegistryTests
{
	private readonly InputRegistry _registry = new();


	[Fact]
	public void AddDevice_AfterUpdate_ExposesDevice()
	{
		var id = Guid.NewGuid();
		var token = _registry.AddDevice(id, new DeviceInfo("Pad", "Gamepad"));

		_registry.Devices.Should().BeEmpty();

		_registry.Update();

		_registry.Devices.Should().ContainSingle().Which.Id.Should().Be(id);
		token.Id.Should().Be(id);
	}


	[Fact]
	public void SetButtonDown_SetsHeldAndPressedEdge()
	{
		var id = Guid.NewGuid();
		var slot = InputSlotId.KeyA;
		_registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		_registry.SetButton(id, slot, true);
		_registry.Update();

		_registry.IsDown(id, slot).Should().BeTrue();
		_registry.IsPressed(id, slot).Should().BeTrue();
		_registry.IsReleased(id, slot).Should().BeFalse();
	}


	[Fact]
	public void PressedEdge_IsClearedOnNextUpdate()
	{
		var id = Guid.NewGuid();
		var slot = InputSlotId.KeyA;
		_registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		_registry.SetButton(id, slot, true);
		_registry.Update();
		_registry.Update();

		_registry.IsDown(id, slot).Should().BeTrue();
		_registry.IsPressed(id, slot).Should().BeFalse();
	}


	[Fact]
	public void SetButtonUp_AfterDown_SetsReleasedEdge()
	{
		var id = Guid.NewGuid();
		var slot = InputSlotId.KeyA;
		_registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		_registry.SetButton(id, slot, true);
		_registry.Update();
		_registry.Update();

		_registry.SetButton(id, slot, false);
		_registry.Update();

		_registry.IsDown(id, slot).Should().BeFalse();
		_registry.IsReleased(id, slot).Should().BeTrue();
		_registry.IsPressed(id, slot).Should().BeFalse();
	}


	[Fact]
	public void FastTap_PreservesBothEdges()
	{
		var id = Guid.NewGuid();
		var slot = InputSlotId.KeyA;
		_registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		_registry.SetButton(id, slot, true);
		_registry.SetButton(id, slot, false);
		_registry.Update();

		_registry.IsDown(id, slot).Should().BeFalse();
		_registry.IsPressed(id, slot).Should().BeTrue();
		_registry.IsReleased(id, slot).Should().BeTrue();
	}


	[Fact]
	public void IsDown_WithoutDevice_IsTrueWhenAnyDeviceHoldsSlot()
	{
		var slot = InputSlotId.KeyA;
		var first = Guid.NewGuid();
		var second = Guid.NewGuid();
		_registry.AddDevice(first, new DeviceInfo("Keyboard", "Keyboard"));
		_registry.AddDevice(second, new DeviceInfo("Pad", "Gamepad"));

		_registry.SetButton(second, slot, true);
		_registry.Update();

		_registry.IsDown(slot).Should().BeTrue();
	}


	[Fact]
	public void SetAxis_StoresAndGetAxis_ReadsValue()
	{
		var id = Guid.NewGuid();
		var slot = InputSlotId.JoystickAxis(0);
		_registry.AddDevice(id, new DeviceInfo("Joystick 0", "Joystick"));

		_registry.SetAxis(id, slot, 0.5f);
		_registry.Update();

		_registry.GetAxis(id, slot).Should().BeApproximately(0.5f, 0.0001f);
	}


	[Fact]
	public void SetPointer_StoresPointerState()
	{
		var deviceId = Guid.NewGuid();
		var pointerId = Guid.NewGuid();
		_registry.AddDevice(deviceId, new DeviceInfo("Mouse", "Mouse"));

		_registry.SetPointer(deviceId, pointerId, new Vector2(12, 34), false);
		_registry.Update();

		_registry.Pointers.Should().ContainSingle();

		var pointer = _registry.Pointers[0];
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
		_registry.AddDevice(deviceId, new DeviceInfo("Mouse", "Mouse"));

		_registry.SetPointer(deviceId, pointerId, new Vector2(0, 0), true);
		_registry.Update();

		_registry.Pointers[0].IsPressed.Should().BeTrue();
		_registry.Pointers[0].IsDown.Should().BeTrue();

		_registry.Update();
		_registry.SetPointer(deviceId, pointerId, new Vector2(1, 1), false);
		_registry.Update();

		_registry.Pointers[0].IsReleased.Should().BeTrue();
		_registry.Pointers[0].IsDown.Should().BeFalse();
	}


	[Fact]
	public void DisposeToken_RemovesDevice()
	{
		var id = Guid.NewGuid();
		var token = _registry.AddDevice(id, new DeviceInfo("Pad", "Gamepad"));
		_registry.Update();

		token.Dispose();
		_registry.Update();

		_registry.Devices.Should().BeEmpty();
	}


	[Fact]
	public void CommitText_RaisesTextCommittedOnUpdate()
	{
		string? committed = null;
		_registry.TextCommitted += text => committed = text;

		_registry.CommitText("hello");
		committed.Should().BeNull();

		_registry.Update();

		committed.Should().Be("hello");
	}


	[Fact]
	public void ReportTextInputVisible_UpdatesStateAndRaisesEvent()
	{
		bool? changed = null;
		_registry.TextInputVisibilityChanged += visible => changed = visible;

		_registry.ReportTextInputVisible(true);
		_registry.Update();

		_registry.IsTextInputVisible.Should().BeTrue();
		changed.Should().BeTrue();
	}


	[Fact]
	public void SetSurfaceSize_UpdatesSurfaceSize()
	{
		_registry.SetSurfaceSize(new Vector2(1280, 720));
		_registry.Update();

		_registry.SurfaceSize.Should().Be(new Vector2(1280, 720));
	}


	[Fact]
	public void SetTextInputVisible_RaisesRequestEvent()
	{
		bool? requested = null;
		_registry.TextInputVisibilityRequested += visible => requested = visible;

		_registry.SetTextInputVisible(true);

		requested.Should().BeTrue();
	}


	[Fact]
	public void WriteToUnknownDevice_IsIgnored()
	{
		_registry.SetButton(Guid.NewGuid(), InputSlotId.KeyA, true);
		_registry.Update();

		_registry.Devices.Should().BeEmpty();
	}


	[Fact]
	public void GetPressed_ReturnsSlotsPressedThisUpdate()
	{
		var id = Guid.NewGuid();
		var slot = InputSlotId.KeyA;
		_registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		_registry.SetButton(id, slot, true);
		_registry.Update();

		_registry.GetPressed(id).Should().ContainSingle().Which.Should().Be(slot);
		_registry.GetHeld(id).Should().Contain(slot);
		_registry.GetReleased(id).Should().BeEmpty();

		_registry.Update();

		_registry.GetPressed(id).Should().BeEmpty();
		_registry.GetHeld(id).Should().Contain(slot);
	}


	[Fact]
	public void GetReleased_ReturnsSlotsReleasedThisUpdate()
	{
		var id = Guid.NewGuid();
		var slot = InputSlotId.KeyA;
		_registry.AddDevice(id, new DeviceInfo("Keyboard", "Keyboard"));

		_registry.SetButton(id, slot, true);
		_registry.Update();
		_registry.Update();

		_registry.SetButton(id, slot, false);
		_registry.Update();

		_registry.GetReleased(id).Should().ContainSingle().Which.Should().Be(slot);
		_registry.GetHeld(id).Should().BeEmpty();
	}


	[Fact]
	public void SlotQueries_ForUnknownDevice_ReturnEmpty()
	{
		_registry.GetPressed(Guid.NewGuid()).Should().BeEmpty();
		_registry.GetReleased(Guid.NewGuid()).Should().BeEmpty();
		_registry.GetHeld(Guid.NewGuid()).Should().BeEmpty();
	}


	[Fact]
	public void AnyKey_IsDetectedThroughDeviceKindFilter()
	{
		var keyboard = Guid.NewGuid();
		var gamepad = Guid.NewGuid();
		_registry.AddDevice(keyboard, new DeviceInfo("Keyboard", "Keyboard"));
		_registry.AddDevice(gamepad, new DeviceInfo("Pad", "Gamepad"));

		_registry.SetButton(gamepad, InputSlotId.KeyA, true);
		_registry.Update();

		var keyPressedOnKeyboard = _registry.Devices
			.Where(d => d.Info.Kind == "Keyboard")
			.Any(d => _registry.GetPressed(d.Id).Count > 0);

		keyPressedOnKeyboard.Should().BeFalse();

		_registry.SetButton(keyboard, InputSlotId.KeySpace, true);
		_registry.Update();

		keyPressedOnKeyboard = _registry.Devices
			.Where(d => d.Info.Kind == "Keyboard")
			.Any(d => _registry.GetPressed(d.Id).Count > 0);

		keyPressedOnKeyboard.Should().BeTrue();
	}
}