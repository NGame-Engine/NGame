using System.Drawing;
using Myra.Graphics2D.UI;
using Myra.Platform;
using NGame.Engine;

namespace NGame.Plugin.MyraUI;



internal sealed class MyraPlatform(IInput input, MyraRenderer renderer) : IMyraPlatform
{
	private static readonly Dictionary<Keys, string> KeyNames = new()
	{
		[Keys.Back] = "Backspace",
		[Keys.LeftShift] = "ShiftLeft",
		[Keys.RightShift] = "ShiftRight",
		[Keys.LeftControl] = "ControlLeft",
		[Keys.RightControl] = "ControlRight",
		[Keys.LeftAlt] = "AltLeft",
		[Keys.RightAlt] = "AltRight",
	};


	public Point ViewSize =>
			new((int)input.SurfaceSize.X, (int)input.SurfaceSize.Y);

	public IMyraRenderer Renderer { get; } = renderer;


	public MouseInfo GetMouseInfo()
	{
		var mouseDevice = input
				.Devices
				.FirstOrDefault(device => device.Info.Kind == "Mouse");

		var pointer = mouseDevice != null
				? input.Pointers.FirstOrDefault(
						candidate => candidate.DeviceId == mouseDevice.Id
				)
				: input.Pointers.FirstOrDefault();

		var left = mouseDevice != null &&
				input.IsDown(mouseDevice.Id, InputId.MouseLeft);
		var middle = mouseDevice != null &&
				input.IsDown(mouseDevice.Id, InputId.MouseMiddle);
		var right = mouseDevice != null &&
				input.IsDown(mouseDevice.Id, InputId.MouseRight);
		var wheel = mouseDevice != null
				? input.GetAxis(mouseDevice.Id, InputId.MouseWheel)
				: 0f;

		return new MouseInfo
		{
			Position = new Point((int)pointer.Position.X, (int)pointer.Position.Y),
			IsLeftButtonDown = left,
			IsMiddleButtonDown = middle,
			IsRightButtonDown = right,
			Wheel = wheel,
		};
	}


	public void SetKeysDown(bool[] keys)
	{
		var keyboard = input
				.Devices
				.FirstOrDefault(device => device.Info.Kind == "Keyboard");

		for (var i = 0; i < keys.Length; i++)
		{
			if (keyboard == null)
			{
				keys[i] = false;
				continue;
			}

			var key = (Keys)i;
			var name = KeyNames.GetValueOrDefault(key, key.ToString());
			keys[i] = input.IsDown(keyboard.Id, new InputId($"key.{name}"));
		}
	}


	public void SetMouseCursorType(MouseCursorType mouseCursorType) =>
			input.SetCursor(
					mouseCursorType switch
					{
						MouseCursorType.Arrow => CursorStyle.Arrow,
						MouseCursorType.IBeam => CursorStyle.IBeam,
						MouseCursorType.Wait => CursorStyle.Wait,
						MouseCursorType.Crosshair => CursorStyle.Crosshair,
						MouseCursorType.WaitArrow => CursorStyle.WaitArrow,
						MouseCursorType.SizeNWSE => CursorStyle.ResizeNWSE,
						MouseCursorType.SizeNESW => CursorStyle.ResizeNESW,
						MouseCursorType.SizeWE => CursorStyle.ResizeEW,
						MouseCursorType.SizeNS => CursorStyle.ResizeNS,
						MouseCursorType.SizeAll => CursorStyle.Move,
						MouseCursorType.No => CursorStyle.NotAllowed,
						MouseCursorType.Hand => CursorStyle.Hand,
						_ => CursorStyle.Arrow,
					}
			);


	public TouchCollection GetTouchState() => TouchCollection.Empty;
}
