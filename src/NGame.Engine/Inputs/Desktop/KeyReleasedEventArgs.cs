using NGame.Engine;

namespace NGame.Inputs.Desktop;



public sealed class KeyReleasedEventArgs(KeyCode keyCode) : EventArgs
{
	public KeyCode KeyCode { get; } = keyCode;
}
