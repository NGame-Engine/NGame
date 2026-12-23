using System.Drawing;
using Myra.Graphics2D.UI;
using Myra.Platform;
using NGame.Platform.Desktop.Inputs;
using Silk.NET.Input;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics.Gui;



internal class MyraPlatform(
	IView view,
	INgMyraRenderer myraRenderer,
	InputContextWrapper inputContextWrapper
) : IMyraPlatform
{
	public Point ViewSize => view.FramebufferSize.ToPoint();
	public IMyraRenderer Renderer { get; } = myraRenderer;


	public MouseInfo GetMouseInfo()
	{
		var mice = inputContextWrapper.InputContext.Mice;
		if (!mice.Any()) return default;

		var mouse = mice[0];

		return new MouseInfo
		{
			Position = mouse.Position.ToPoint(),
			IsLeftButtonDown = mouse.IsButtonPressed(MouseButton.Left),
			IsMiddleButtonDown = mouse.IsButtonPressed(MouseButton.Middle),
			IsRightButtonDown = mouse.IsButtonPressed(MouseButton.Right),
			Wheel =
				mouse.ScrollWheels.Any()
					? mouse.ScrollWheels[0].Y
					: 0f,
		};
	}


	private static readonly Dictionary<Keys, Key> _keysMap =
		Enum
			.GetValues<Keys>()
			.Select(x =>
				{
					var myraName = Enum.GetName(x);
					var isFound = Enum.TryParse(myraName, out Key silkKey);

					return new
					{
						IsFound = isFound,
						MyraKey = x,
						SilkKey = silkKey,
					};
				}
			)
			.Where(x => x.IsFound)
			.Select(x => new { x.MyraKey, x.SilkKey })
			.Append(new { MyraKey = Keys.Back, SilkKey = Key.Backspace })
			.Append(new { MyraKey = Keys.LeftShift, SilkKey = Key.ShiftLeft })
			.Append(new { MyraKey = Keys.RightShift, SilkKey = Key.ShiftRight })
			.ToDictionary(
				x => x.MyraKey,
				x => x.SilkKey
			);


	public void SetKeysDown(bool[] keys)
	{
		var state = inputContextWrapper.InputContext.Keyboards[0];

		for (var i = 0; i < keys.Length; ++i)
		{
			var ks = (Keys)i;
			if (_keysMap.TryGetValue(ks, out var key))
			{
				keys[i] = state.IsKeyPressed(key);
			}
			else
			{
				keys[i] = false;
			}
		}
	}


	public void SetMouseCursorType(MouseCursorType mouseCursorType)
	{
		var mice = inputContextWrapper.InputContext.Mice;
		if (!mice.Any()) return;

		var mouse = mice[0];

		mouse.Cursor.StandardCursor =
			mouseCursorType switch
			{
				MouseCursorType.Arrow => StandardCursor.Arrow,
				MouseCursorType.IBeam => StandardCursor.IBeam,
				MouseCursorType.Wait => StandardCursor.Wait,
				MouseCursorType.Crosshair => StandardCursor.Crosshair,
				MouseCursorType.WaitArrow => StandardCursor.WaitArrow,
				MouseCursorType.SizeNWSE => StandardCursor.NwseResize,
				MouseCursorType.SizeNESW => StandardCursor.NeswResize,
				MouseCursorType.SizeWE => StandardCursor.HResize,
				MouseCursorType.SizeNS => StandardCursor.VResize,
				MouseCursorType.SizeAll => StandardCursor.ResizeAll,
				MouseCursorType.No => StandardCursor.NotAllowed,
				MouseCursorType.Hand => StandardCursor.Hand,
				_ =>
					throw new ArgumentOutOfRangeException(
						nameof(mouseCursorType),
						mouseCursorType,
						null
					),
			};
	}


	public TouchCollection GetTouchState()
	{
		Console.WriteLine("MyraPlatform requests TouchCollection");
		return TouchCollection.Empty;
		/*var touchLocations =
			inputContextWrapper
				.InputContext
				.Mice
				.Where(x => x.IsButtonPressed(MouseButton.Left))
				.Select(x => new TouchLocation { Position = x.Position })
				.ToList();*/
	}
}
