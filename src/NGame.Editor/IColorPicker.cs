namespace NGame.Editor;



/// <summary>
/// Opens the editor's color picker dialog.
/// </summary>
public interface IColorPicker
{
	/// <summary>
	/// Asks the user to pick a color, starting from <paramref name="initial"/>.
	/// Returns the chosen color, or <c>null</c> when the user cancels.
	/// </summary>
	/// <param name="initial">The color the picker starts with.</param>
	/// <param name="owner">
	/// The control or window the dialog should be owned by, when available.
	/// </param>
	Task<EditorColor?> PickColorAsync(EditorColor initial, object? owner);
}
