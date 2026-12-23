using NGame.Engine;
using Silk.NET.Input;

namespace NGame.Platform.Desktop.Inputs;



public static class MouseButtonMapper
{
	public static InputId ToInputSlotId(this MouseButton button) =>
		button switch
		{
			MouseButton.Left => InputId.MouseLeft,
			MouseButton.Right => InputId.MouseRight,
			MouseButton.Middle => InputId.MouseMiddle,
			MouseButton.Button4 => InputId.MouseXButton1,
			MouseButton.Button5 => InputId.MouseXButton2,
			_ => InputId.MouseUnknown,
		};
}
