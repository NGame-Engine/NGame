using NGame.Engine;
using Silk.NET.Input;

namespace NGame.Platform.Desktop.Inputs;



public static class JoystickAxisMapper
{
	public static JoystickAxis ToNGameAxis(this Axis axis) =>
		axis.Index switch
		{
			(int)JoystickAxis.X => JoystickAxis.X,
			(int)JoystickAxis.Y => JoystickAxis.Y,
			(int)JoystickAxis.Z => JoystickAxis.Z,
			(int)JoystickAxis.R => JoystickAxis.R,
			(int)JoystickAxis.U => JoystickAxis.U,
			(int)JoystickAxis.V => JoystickAxis.V,
			_ => JoystickAxis.Unknown
		};
}
