using Microsoft.Extensions.Logging;
using NGame.Editor.App.EditorIcons;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.Core.Assets;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public interface IDirectoryOverviewPresenter
{
	void ChangeRootDirectory(IAbsoluteDirectoryPath projectDirectory);
	void RefreshRootDirectory();
	void AddPath(FileSystemEventArgs e);
	void ChangeAtPath(FileSystemEventArgs e);
	void RemovePath(FileSystemEventArgs e);
	void RenamePath(RenamedEventArgs e);
}



public class DirectoryOverviewPresenter(
	ILogger<DirectoryOverviewPresenter> logger,
	DirectoryOverviewViewModel directoryOverviewViewModel,
	ISolutionSessionProvider sessionProvider,
	IEditorIconImages editorIconImages
) : IDirectoryOverviewPresenter
{
	public void ChangeRootDirectory(IAbsoluteDirectoryPath projectDirectory)
	{
		directoryOverviewViewModel.SelectedDirectories.Clear();

		directoryOverviewViewModel.RootDirectory =
			CreateDirectoryViewModel(projectDirectory);

		AddDirectoryRecursively(directoryOverviewViewModel.RootDirectory, projectDirectory);
		directoryOverviewViewModel.RefreshFilter();
	}


	public void RefreshRootDirectory()
	{
		var root = directoryOverviewViewModel.RootDirectory;
		if (root == null) return;

		var selectedPaths = directoryOverviewViewModel.SelectedDirectories
			.Select(x => x.AbsoluteDirectoryPath.PathExport)
			.ToList();

		ChangeRootDirectory(root.AbsoluteDirectoryPath);

		foreach (var path in selectedPaths)
		{
			var directory = FindDirectory(
				directoryOverviewViewModel.RootDirectory!,
				DirectoryPath.ParseAbsolute(path)
			);
			if (directory != null)
			{
				directoryOverviewViewModel.SelectedDirectories.Add(directory);
			}
		}
	}


	public void AddPath(FileSystemEventArgs e)
	{
		if (AddPathCore(e)) directoryOverviewViewModel.RefreshFilter();
	}


	private bool AddPathCore(FileSystemEventArgs e)
	{
		var rootViewModel = directoryOverviewViewModel.RootDirectory;
		if (rootViewModel == null) return false;
		if (AssetFileConventions.IsIgnoredPath(
				rootViewModel.AbsoluteDirectoryPath.PathExport,
				e.FullPath
			))
		{
			return false;
		}

		if (Directory.Exists(e.FullPath))
		{
			var directoryPath = DirectoryPath.ParseAbsolute(e.FullPath);
			var parent = FindDirectory(rootViewModel, directoryPath.ParentDirectory!);
			if (parent == null || parent.Directories.Any(x => x.AbsoluteDirectoryPath == directoryPath))
			{
				return false;
			}

			var viewModel = CreateDirectoryViewModel(directoryPath);
			parent.Directories.Add(viewModel);
			AddDirectoryRecursively(viewModel, directoryPath);
			return true;
		}

		if (!File.Exists(e.FullPath)) return false;

		var filePath = FilePath.ParseAbsolute(e.FullPath);
		var fileParent = FindDirectory(rootViewModel, filePath.ParentDirectory);
		if (fileParent == null) return false;

		return AddFile(fileParent, filePath);
	}


	public void ChangeAtPath(FileSystemEventArgs e)
	{
		logger.LogDebug("File {Path} changed", e.FullPath);
	}


	public void RemovePath(FileSystemEventArgs e)
	{
		var rootViewModel = directoryOverviewViewModel.RootDirectory;
		if (rootViewModel == null) return;

		if (RemovePath(rootViewModel, e.FullPath))
		{
			directoryOverviewViewModel.RefreshFilter();
		}
	}


	public void RenamePath(RenamedEventArgs e)
	{
		var rootViewModel = directoryOverviewViewModel.RootDirectory;
		if (rootViewModel == null) return;

		var changed = RemovePath(rootViewModel, e.OldFullPath);
		changed |= AddPathCore(
			new FileSystemEventArgs(WatcherChangeTypes.Created, e.FullPath, e.Name)
		);
		if (changed) directoryOverviewViewModel.RefreshFilter();
	}


	private void AddDirectoryRecursively(
		DirectoryViewModel parentDirectory,
		IAbsoluteDirectoryPath directoryPath
	)
	{
		foreach (var absoluteFilePath in directoryPath.GetChildFiles())
		{
			AddFile(parentDirectory, absoluteFilePath);
		}

		foreach (var absoluteDirectoryPath in directoryPath.GetChildDirectories())
		{
			var name = absoluteDirectoryPath.Name;
			if (AssetFileConventions.IgnoredFolders.Contains(name)) continue;

			var viewModel = CreateDirectoryViewModel(absoluteDirectoryPath);
			parentDirectory.Directories.Add(viewModel);
			AddDirectoryRecursively(viewModel, absoluteDirectoryPath);
		}
	}


	private bool AddFile(DirectoryViewModel directory, IAbsoluteFilePath filePath)
	{
		var path = filePath.PathExport;
		var isSidecar = path.EndsWith(AssetFileConventions.SidecarSuffix, StringComparison.Ordinal);

		if (isSidecar)
		{
			var dataPath = path[..^AssetFileConventions.SidecarSuffix.Length];
			var dataFile = directory.Files
				.FirstOrDefault(x => x.AbsoluteFilePath.PathExport == dataPath);
			if (dataFile != null) directory.Files.Remove(dataFile);
		}
		else
		{
			var sidecarPath = path + AssetFileConventions.SidecarSuffix;
			if (directory.Files.Any(x => x.AbsoluteFilePath.PathExport == sidecarPath)) return false;
			if (File.Exists(sidecarPath)) return false;
		}

		if (directory.Files.Any(x => x.AbsoluteFilePath.PathExport == path)) return false;

		directory.Files.Add(CreateFileViewModel(filePath));
		return true;
	}


	private DirectoryViewModel CreateDirectoryViewModel(
		IAbsoluteDirectoryPath directoryPath
	) =>
		new(
			directoryPath,
			new ContextMenuViewModel([]),
			editorIconImages.Directory
		);


	private FileViewModel CreateFileViewModel(IAbsoluteFilePath filePath)
	{
		var assetFile = sessionProvider.Current?.Assets.Files
			.FirstOrDefault(x => x.FilePath == filePath.PathExport);

		return new FileViewModel(
			filePath,
			assetFile?.Discriminator,
			assetFile?.DataFilePath
		);
	}


	private static DirectoryViewModel? FindDirectory(
		DirectoryViewModel root,
		IAbsoluteDirectoryPath path
	)
	{
		if (root.AbsoluteDirectoryPath == path) return root;

		return root.Directories
			.Select(directory => FindDirectory(directory, path))
			.FirstOrDefault(x => x != null);
	}


	private bool RemovePath(DirectoryViewModel root, string fullPath)
	{
		var file = root.Files.FirstOrDefault(x => x.AbsoluteFilePath.PathExport == fullPath);
		if (file != null)
		{
			root.Files.Remove(file);

			if (fullPath.EndsWith(AssetFileConventions.SidecarSuffix, StringComparison.Ordinal))
			{
				var dataPath = fullPath[..^AssetFileConventions.SidecarSuffix.Length];
				if (File.Exists(dataPath))
				{
					AddFile(root, FilePath.ParseAbsolute(dataPath));
				}
			}

			return true;
		}

		var directory = root.Directories
			.FirstOrDefault(x => x.AbsoluteDirectoryPath.PathExport == fullPath);

		if (directory != null)
		{
			root.Directories.Remove(directory);
			return true;
		}

		foreach (var child in root.Directories)
		{
			if (RemovePath(child, fullPath)) return true;
		}

		return false;
	}
}
