using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine.Inputs;



public class InputIdTests
{
	[Fact]
	public void SameValue_AreEqual()
	{
		var a = new InputId("gamepad.south");
		var b = new InputId("gamepad.south");

		a.Should().Be(b);
		a.GetHashCode().Should().Be(b.GetHashCode());
	}


	[Fact]
	public void DifferentValues_AreNotEqual()
	{
		new InputId("gamepad.south")
			.Should()
			.NotBe(new InputId("gamepad.north"));
	}


	[Fact]
	public void ToString_ReturnsValue()
	{
		new InputId("vr.grip").ToString().Should().Be("vr.grip");
	}
}



public class InputSlotIdConstantsTests
{
	[Fact]
	public void KeyA_IsHardcodedString()
	{
		InputId.KeyA.ToString().Should().Be("key.A");
	}


	[Fact]
	public void JoystickButton_BuildsSlotFromIndex()
	{
		InputId.JoystickButton(3).ToString().Should().Be("joystick.button.3");
	}
}
