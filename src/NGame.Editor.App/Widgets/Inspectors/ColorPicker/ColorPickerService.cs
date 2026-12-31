using Avalonia;
using Avalonia.Controls;
using NGame.Editor;
using NGame.Editor.App.Solutions;

namespace NGame.Editor.App.Widgets.Inspectors.ColorPicker;



public sealed class ColorPickerService(ISolutionSessionProvider sessionProvider)
	: IColorPicker
{
	public async Task<EditorColor?> PickColorAsync(
		EditorColor initial,
		object? owner
	)
	{
		var ownerWindow = owner is Visual visual
			? TopLevel.GetTopLevel(visual) as Window
			: null;
		if (ownerWindow == null) return null;

		var palettes = sessionProvider.Current?.Palettes?.Palettes ?? [];
		var dialog = new ColorPickerDialog(initial, palettes);

		await dialog.ShowDialog(ownerWindow);
		return dialog.Result;
	}
}
