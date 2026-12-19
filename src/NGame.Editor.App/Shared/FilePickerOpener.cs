using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using NGame.Editor.App.Windows.Launcher;
using Singulink.IO;

namespace NGame.Editor.App.Shared;



public interface IFilePickerOpener
{
	Task<List<IAbsoluteFilePath>> OpenFilePicker(
		IStorageProvider storageProvider,
		OpenFileOptions openFileOptions
	);


	Task<List<IAbsoluteDirectoryPath>> OpenFolderPicker(
		IStorageProvider storageProvider,
		OpenFolderOptions openFolderOptions
	);
}



public class FilePickerOpener : IFilePickerOpener
{
	public async Task<List<IAbsoluteFilePath>> OpenFilePicker(
		IStorageProvider storageProvider,
		OpenFileOptions openFileOptions
	) =>
		await storageProvider
			.OpenFilePickerAsync(
				new FilePickerOpenOptions
				{
					Title = openFileOptions.Title,
					AllowMultiple = openFileOptions.AllowMultiple,
					FileTypeFilter = openFileOptions.FileTypeFilter?
						.Select(x => new FilePickerFileType(x.Name) { Patterns = x.Patterns })
						.ToList(),
					SuggestedStartLocation =
						openFileOptions.SuggestedStartLocation == null
							? null
							: await storageProvider.TryGetFolderFromPathAsync(openFileOptions.SuggestedStartLocation)
				}
			)
			.ContinueWith(x =>
				x
					.Result
					.Select(file => Uri.UnescapeDataString(file.Path.AbsolutePath))
					.Select(path => FilePath.ParseAbsolute(path))
					.ToList()
			);


	public async Task<List<IAbsoluteDirectoryPath>> OpenFolderPicker(
		IStorageProvider storageProvider,
		OpenFolderOptions openFolderOptions
	) =>
		await storageProvider.OpenFolderPickerAsync(
				new FolderPickerOpenOptions
				{
					Title = openFolderOptions.Title,
					AllowMultiple = openFolderOptions.AllowMultiple,
					SuggestedStartLocation =
						openFolderOptions.SuggestedStartLocation == null
							? null
							: await storageProvider.TryGetFolderFromPathAsync(openFolderOptions.SuggestedStartLocation)
				}
			)
			.ContinueWith(x =>
				x
					.Result
					.Select(folder => Uri.UnescapeDataString(folder.Path.AbsolutePath))
					.Select(path => DirectoryPath.ParseAbsolute(path))
					.ToList()
			);
}
