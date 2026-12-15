using NGame.Engine;

namespace NGame.Inputs.Desktop;



public sealed class KeyPressedEventArgs(KeyCode keyCode) : EventArgs
{
	public KeyCode KeyCode { get; } = keyCode;
}
