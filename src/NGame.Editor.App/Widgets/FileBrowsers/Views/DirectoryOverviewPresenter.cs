using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using NGame.Editor.Core.Assets;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public interface IDirectoryOverviewPresenter
{
	void ChangeRootDirectory(IAbsoluteDirectoryPath projectDirectory);
	void AddPath(object sender, FileSystemEventArgs e);
	void ChangeAtPath(object sender, FileSystemEventArgs e);
	void RemovePath(object sender, FileSystemEventArgs e);
	void RenamePath(object sender, RenamedEventArgs e);
}



public class DirectoryOverviewPresenter(
	ILogger<DirectoryOverviewPresenter> logger,
	DirectoryOverviewViewModel directoryOverviewViewModel,
	ISolutionSessionProvider sessionProvider
) : IDirectoryOverviewPresenter
{
	public void ChangeRootDirectory(IAbsoluteDirectoryPath projectDirectory)
	{
		directoryOverviewViewModel.SelectedDirectories.Clear();

		directoryOverviewViewModel.RootDirectory =
			new DirectoryViewModel(projectDirectory, new ContextMenuViewModel([]));

		AddDirectoryRecursively(directoryOverviewViewModel.RootDirectory, projectDirectory);
	}


	public void AddPath(object sender, FileSystemEventArgs e)
	{
		var rootViewModel = directoryOverviewViewModel.RootDirectory;
		if (rootViewModel == null) return;

		if (Directory.Exists(e.FullPath))
		{
			var directoryPath = DirectoryPath.ParseAbsolute(e.FullPath);
			var parent = FindDirectory(rootViewModel, directoryPath.ParentDirectory!);
			if (parent == null || parent.Directories.Any(x => x.AbsoluteDirectoryPath == directoryPath))
			{
				return;
			}

			var viewModel = new DirectoryViewModel(directoryPath, new ContextMenuViewModel([]));
			parent.Directories.Add(viewModel);
			AddDirectoryRecursively(viewModel, directoryPath);
			return;
		}

		if (!File.Exists(e.FullPath)) return;

		var filePath = FilePath.ParseAbsolute(e.FullPath);
		var fileParent = FindDirectory(rootViewModel, filePath.ParentDirectory!);
		if (fileParent == null || fileParent.Files.Any(x => x.AbsoluteFilePath == filePath)) return;

		fileParent.Files.Add(CreateFileViewModel(filePath));
	}


	public void ChangeAtPath(object sender, FileSystemEventArgs e)
	{
		logger.LogDebug("File {Path} changed", e.FullPath);
	}


	public void RemovePath(object sender, FileSystemEventArgs e)
	{
		var rootViewModel = directoryOverviewViewModel.RootDirectory;
		if (rootViewModel == null) return;

		RemovePath(rootViewModel, e.FullPath);
	}


	public void RenamePath(object sender, RenamedEventArgs e)
	{
		var rootViewModel = directoryOverviewViewModel.RootDirectory;
		if (rootViewModel == null) return;

		RemovePath(rootViewModel, e.OldFullPath);
		AddPath(sender, new FileSystemEventArgs(WatcherChangeTypes.Created, e.FullPath, e.Name));
	}


	private void AddDirectoryRecursively(
		DirectoryViewModel parentDirectory,
		IAbsoluteDirectoryPath directoryPath
	)
	{
		foreach (var absoluteFilePath in directoryPath.GetChildFiles())
		{
			parentDirectory.Files.Add(CreateFileViewModel(absoluteFilePath));
		}

		foreach (var absoluteDirectoryPath in directoryPath.GetChildDirectories())
		{
			var name = absoluteDirectoryPath.Name;
			if (AssetFileConventions.IgnoredFolders.Contains(name)) continue;

			var viewModel =
				new DirectoryViewModel(absoluteDirectoryPath, new ContextMenuViewModel([]));
			parentDirectory.Directories.Add(viewModel);
			AddDirectoryRecursively(viewModel, absoluteDirectoryPath);
		}
	}


	private FileViewModel CreateFileViewModel(IAbsoluteFilePath filePath)
	{
		var assetFile = sessionProvider.Current?.Assets.Files
			.FirstOrDefault(x => x.FilePath == filePath.PathExport);

		return new FileViewModel(filePath, assetFile?.Discriminator);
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


	private static void RemovePath(DirectoryViewModel root, string fullPath)
	{
		var file = root.Files.FirstOrDefault(x => x.AbsoluteFilePath.PathExport == fullPath);
		if (file != null)
		{
			root.Files.Remove(file);
			return;
		}

		var directory = root.Directories
			.FirstOrDefault(x => x.AbsoluteDirectoryPath.PathExport == fullPath);

		if (directory != null)
		{
			root.Directories.Remove(directory);
			return;
		}

		foreach (var child in root.Directories)
		{
			RemovePath(child, fullPath);
		}
	}
}
