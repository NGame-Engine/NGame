using NGame.Engine;

namespace NGame.Platform.Desktop.Inputs;



public static class MouseButtonMapper
{
	public static InputSlotId ToInputSlotId(this global::Silk.NET.Input.MouseButton button) =>
		button switch
		{
			global::Silk.NET.Input.MouseButton.Left => InputSlotId.MouseLeft,
			global::Silk.NET.Input.MouseButton.Right => InputSlotId.MouseRight,
			global::Silk.NET.Input.MouseButton.Middle => InputSlotId.MouseMiddle,
			global::Silk.NET.Input.MouseButton.Button4 => InputSlotId.MouseXButton1,
			global::Silk.NET.Input.MouseButton.Button5 => InputSlotId.MouseXButton2,
			_ => InputSlotId.MouseUnknown
		};
}