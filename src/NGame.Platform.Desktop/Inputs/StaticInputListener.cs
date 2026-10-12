using NGame.Engine;
using NGame.UpdateLoop;
using Silk.NET.Input;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Inputs;



public class StaticInputListener(IView view) : IStaticInputListener, IUpdateable
{
	private readonly HashSet<KeyCode> _pressedKeys = [];
	private readonly HashSet<KeyCode> _pressedThisFrameKeys = [];
	private readonly HashSet<KeyCode> _releasedThisFrameKeys = [];


	public void Update()
	{
		view.DoEvents();
		_pressedThisFrameKeys.Clear();
		_releasedThisFrameKeys.Clear();
	}


	public void OnKeyPressed(IKeyboard arg1, Key arg2, int arg3)
	{
		var keyCode = arg2.ToNGameKeyCode();
		_pressedThisFrameKeys.Add(keyCode);
		_pressedKeys.Add(keyCode);
	}


	public void OnKeyReleased(IKeyboard arg1, Key arg2, int arg3)
	{
		var keyCode = arg2.ToNGameKeyCode();
		_releasedThisFrameKeys.Add(keyCode);
		_pressedKeys.Remove(keyCode);
	}


	public bool GetKeyPressed(KeyCode keyCode) =>
		_pressedThisFrameKeys.Contains(keyCode);


	bool IStaticInputListener.GetKeyDown(KeyCode keyCode) =>
		_pressedKeys.Contains(keyCode);


	public bool GetKeyReleased(KeyCode keyCode) =>
		_releasedThisFrameKeys.Contains(keyCode);
}
