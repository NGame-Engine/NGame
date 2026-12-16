using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Engine.Tests.Inputs;



public class InputSlotIdTests
{
	[Fact]
	public void SameValue_AreEqual()
	{
		var a = new InputSlotId("gamepad.south");
		var b = new InputSlotId("gamepad.south");

		a.Should().Be(b);
		a.GetHashCode().Should().Be(b.GetHashCode());
	}


	[Fact]
	public void DifferentValues_AreNotEqual()
	{
		new InputSlotId("gamepad.south")
			.Should()
			.NotBe(new InputSlotId("gamepad.north"));
	}


	[Fact]
	public void ToString_ReturnsValue()
	{
		new InputSlotId("vr.grip").ToString().Should().Be("vr.grip");
	}
}



public class InputSlotsTests
{
	[Fact]
	public void Key_BuildsSlotFromKeyCode()
	{
		InputSlots.Key(KeyCode.A).ToString().Should().Be("key.A");
	}


	[Fact]
	public void JoystickButton_BuildsSlotFromIndex()
	{
		InputSlots.JoystickButton(3).ToString().Should().Be("joystick.button.3");
	}
}