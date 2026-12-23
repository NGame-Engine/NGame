using NGame.Engine;

namespace NGame.Platform.Desktop.Inputs;



internal sealed class DesktopClipboard(InputContextWrapper inputContextWrapper) : IClipboard
{
	private string? _fallback;


	public string? GetText()
	{
		var keyboard = inputContextWrapper.InputContext.Keyboards.FirstOrDefault();
		return keyboard?.ClipboardText ?? _fallback;
	}


	public void SetText(string? text)
	{
		_fallback = text;

		var keyboard = inputContextWrapper.InputContext.Keyboards.FirstOrDefault();
		if (keyboard == null) return;

		keyboard.ClipboardText = text ?? string.Empty;
	}
}
