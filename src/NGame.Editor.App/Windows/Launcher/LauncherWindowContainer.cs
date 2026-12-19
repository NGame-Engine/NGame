using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Windows.Launcher.Widgets.LauncherWindows;
using Singulink.IO;

namespace NGame.Editor.App.Windows.Launcher;



public class OpenFileOptions
{
	public string? Title { get; init; }
	public string? SuggestedStartLocation { get; init; }
	public bool AllowMultiple { get; init; }
	public IReadOnlyList<FileType>? FileTypeFilter { get; init; }
}



public sealed class FileType
{
	public string Name { get; init; } = "";
	public IReadOnlyList<string>? Patterns { get; init; }
}



public class OpenFolderOptions
{
	public string? Title { get; init; }
	public string? SuggestedStartLocation { get; init; }
	public bool AllowMultiple { get; init; }
}



public interface ILauncherWindow
{
	LauncherWindow? LauncherWindow { get; }

	void Open();
	Task<List<IAbsoluteFilePath>> AskUserToPickFile(OpenFileOptions openFileOptions);
	Task<List<IAbsoluteDirectoryPath>> AskUserToPickFolder(OpenFolderOptions openFolderOptions);
	void Close();
}



public class LauncherWindowContainer(
	LauncherWindowViewModel launcherWindowViewModel,
	IFilePickerOpener filePickerOpener
) : ILauncherWindow
{
	public LauncherWindow? LauncherWindow { get; set; }
	private IStorageProvider? StorageProvider { get; set; }


	public void Open()
	{
		if (LauncherWindow != null) throw new InvalidOperationException();

		LauncherWindow = new LauncherWindow { DataContext = launcherWindowViewModel };

		var topLevel = TopLevel.GetTopLevel(LauncherWindow) ?? throw new InvalidOperationException();
		StorageProvider = topLevel.StorageProvider ?? throw new InvalidOperationException();

		LauncherWindow.Show();
	}


	public async Task<List<IAbsoluteFilePath>> AskUserToPickFile(OpenFileOptions openFileOptions) =>
		await filePickerOpener.OpenFilePicker(StorageProvider!, openFileOptions);


	public async Task<List<IAbsoluteDirectoryPath>> AskUserToPickFolder(OpenFolderOptions openFolderOptions) =>
		await filePickerOpener.OpenFolderPicker(StorageProvider!, openFolderOptions);


	public void Close()
	{
		if (LauncherWindow == null) throw new InvalidOperationException();

		LauncherWindow.Close();
		LauncherWindow = null;
	}
}
