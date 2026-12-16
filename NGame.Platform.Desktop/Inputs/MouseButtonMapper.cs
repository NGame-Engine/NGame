using NGame.Engine;

namespace NGame.Platform.Desktop.Inputs;



public static class MouseButtonMapper
{
	public static InputId ToInputSlotId(this global::Silk.NET.Input.MouseButton button) =>
		button switch
		{
			global::Silk.NET.Input.MouseButton.Left => InputId.MouseLeft,
			global::Silk.NET.Input.MouseButton.Right => InputId.MouseRight,
			global::Silk.NET.Input.MouseButton.Middle => InputId.MouseMiddle,
			global::Silk.NET.Input.MouseButton.Button4 => InputId.MouseXButton1,
			global::Silk.NET.Input.MouseButton.Button5 => InputId.MouseXButton2,
			_ => InputId.MouseUnknown
		};
}
