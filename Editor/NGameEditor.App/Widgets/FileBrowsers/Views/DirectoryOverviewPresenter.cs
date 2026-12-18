using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.ContextMenus.Views;
using Singulink.IO;

namespace NGameEditor.App.Widgets.FileBrowsers.Views;



public interface IDirectoryOverviewPresenter
{
	void ChangeRootDirectory(IAbsoluteDirectoryPath solutionDirectory);
	void AddPath(object sender, FileSystemEventArgs e);
	void ChangeAtPath(object sender, FileSystemEventArgs e);
	void RemovePath(object sender, FileSystemEventArgs e);
	void RenamePath(object sender, RenamedEventArgs e);
}



public class DirectoryOverviewPresenter(
	ILogger<DirectoryOverviewPresenter> logger,
	DirectoryOverviewViewModel directoryOverviewViewModel
) : IDirectoryOverviewPresenter
{
	public void ChangeRootDirectory(IAbsoluteDirectoryPath solutionDirectory)
	{
		directoryOverviewViewModel.SelectedDirectories.Clear();

		directoryOverviewViewModel.RootDirectory =
			new DirectoryViewModel(solutionDirectory, new ContextMenuViewModel([]));

		AddDirectoryRecursively(directoryOverviewViewModel.RootDirectory, solutionDirectory);
	}


	private static void AddDirectoryRecursively(
		DirectoryViewModel parentDirectory,
		IAbsoluteDirectoryPath directoryPath
	)
	{
		foreach (var absoluteFilePath in directoryPath.GetChildFiles())
		{
			var fileViewModel = new FileViewModel(absoluteFilePath, null);
			parentDirectory.Files.Add(fileViewModel);
		}

		foreach (var absoluteDirectoryPath in directoryPath.GetChildDirectories())
		{
			var viewModel = new DirectoryViewModel(absoluteDirectoryPath, new ContextMenuViewModel([]));
			parentDirectory.Directories.Add(viewModel);
			AddDirectoryRecursively(viewModel, absoluteDirectoryPath);
		}
	}


	public void AddPath(object sender, FileSystemEventArgs e)
	{
		var rootViewModel =
			directoryOverviewViewModel.RootDirectory ??
			throw new InvalidOperationException("No root directory");

		var isFile = File.Exists(e.FullPath);

		IAbsolutePath path =
			isFile
				? FilePath.ParseAbsolute(e.FullPath)
				: DirectoryPath.ParseAbsolute(e.FullPath);

		var pathParts =
			path.GetParts(rootViewModel.AbsoluteDirectoryPath);

		var currentViewModel = rootViewModel;
		for (int i = 0; i < pathParts.Count; i++)
		{
			var pathPart = pathParts[i];

			if (isFile && i == pathParts.Count - 1)
			{
				var absoluteFilePath = (IAbsoluteFilePath)pathPart;
				var fileViewModel = new FileViewModel(absoluteFilePath, null);
				currentViewModel.Files.Add(fileViewModel);
				continue;
			}

			var directory = currentViewModel.Directories
				.FirstOrDefault(x => x.AbsoluteDirectoryPath == pathPart);

			if (directory == null)
			{
				var absoluteDirectoryPath = (IAbsoluteDirectoryPath)pathPart;
				directory = new DirectoryViewModel(absoluteDirectoryPath, new ContextMenuViewModel([]));
				currentViewModel.Directories.Add(directory);
			}

			currentViewModel = directory;
		}
	}


	public void ChangeAtPath(object sender, FileSystemEventArgs e)
	{
		logger.LogInformation("File {Path} changed", e.FullPath);
	}


	public void RemovePath(object sender, FileSystemEventArgs e)
	{
		var rootViewModel =
			directoryOverviewViewModel.RootDirectory ??
			throw new InvalidOperationException("No root directory");

		var isFile = File.Exists(e.FullPath);

		IAbsolutePath path =
			isFile
				? FilePath.ParseAbsolute(e.FullPath)
				: DirectoryPath.ParseAbsolute(e.FullPath);

		var pathParts =
			path.GetParts(rootViewModel.AbsoluteDirectoryPath);

		var parentDirectory = path.ParentDirectory!;
		var currentViewModel = rootViewModel;
		foreach (var pathPart in pathParts)
		{
			if (pathPart == parentDirectory)
			{
				var partIsFile = File.Exists(pathPart.PathExport);

				if (partIsFile)
				{
					var fileViewModel =
						currentViewModel.Files
							.First(model => model.AbsoluteFilePath == pathPart);

					currentViewModel.Files.Remove(fileViewModel);
				}
				else
				{
					var directoryViewModel = currentViewModel.Directories
						.First(x => x.AbsoluteDirectoryPath == pathPart);

					currentViewModel.Directories.Remove(directoryViewModel);
				}

				break;
			}

			var directory = currentViewModel.Directories
				.First(x => x.AbsoluteDirectoryPath == pathPart);

			currentViewModel = directory;
		}
	}


	public void RenamePath(object sender, RenamedEventArgs e)
	{
		throw new NotImplementedException(e.OldFullPath);
	}
}



public static class PathExtensions
{
	public static List<IAbsolutePath> GetParts(
		this IAbsolutePath target,
		IAbsoluteDirectoryPath root
	)
	{
		var parts = new List<IAbsolutePath>();

		for (IAbsolutePath? currentPath = target; currentPath != root; currentPath = currentPath.ParentDirectory)
		{
			if (currentPath == null)
			{
				throw new InvalidOperationException(
					$"{target.PathExport} is not in {root.PathExport}");
			}

			parts.Add(currentPath);
		}

		parts.Reverse();
		return parts;
	}
}
