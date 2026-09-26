using Silk.NET.Input;

namespace NGame.Platform.Desktop.Inputs;



public static class MouseButtonMapper
{
	public static global::NGame.Engine.MouseButton ToNGameMouseButton(this MouseButton button) =>
		button switch
		{
			MouseButton.Left => Engine.MouseButton.Left,
			MouseButton.Right => Engine.MouseButton.Right,
			MouseButton.Middle => Engine.MouseButton.Middle,
			MouseButton.Button4 => Engine.MouseButton.XButton1,
			MouseButton.Button5 => Engine.MouseButton.XButton2,
			_ => Engine.MouseButton.Unknown
		};
}
