using Avalonia.Input;
using Avalonia.Platform.Storage;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public static class FileDropHelper
{
	public static IReadOnlyList<string> GetDroppedFiles(IDataTransfer? dataTransfer)
	{
		var storageItems = dataTransfer?.TryGetFiles();
		if (storageItems == null) return [];

		return storageItems
			.Select(item => item.TryGetLocalPath())
			.Where(path => !string.IsNullOrEmpty(path) && File.Exists(path))
			.Select(path => path!)
			.ToList();
	}


	public static bool IsMove(DragEventArgs e) =>
		e.KeyModifiers.HasFlag(KeyModifiers.Shift);


	public static DragDropEffects GetEffect(DragEventArgs e) =>
		IsMove(e) ? DragDropEffects.Move : DragDropEffects.Copy;
}
