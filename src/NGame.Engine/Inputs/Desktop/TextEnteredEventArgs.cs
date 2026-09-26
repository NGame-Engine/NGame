namespace NGame.Inputs.Desktop;



public sealed class TextEnteredEventArgs(string text) : EventArgs
{
	public string Text { get; } = text;
}
