namespace NGame.Engine;



/// <summary>
/// Clipboard access for scripts and UI plugins. Registered by the platform.
/// </summary>
public interface IClipboard
{
	/// <summary>The current clipboard text, or null when it is empty or unavailable.</summary>
	string? GetText();


	/// <summary>Replaces the clipboard text. Null clears it.</summary>
	void SetText(string? text);
}
