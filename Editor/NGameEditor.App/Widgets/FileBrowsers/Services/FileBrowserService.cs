using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Projects;
using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Widgets.Progress.Data;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.Core.Assets;
using Singulink.IO;

namespace NGameEditor.App.Widgets.FileBrowsers.Services;



public interface IFileBrowserService
{
	void AddAssetFileOpener(string discriminator, IAssetFileOpener assetFileOpener);
	void ShowProject(ProjectId projectId);
	void OpenFile(IAbsoluteFilePath filePath);
}



public interface IAssetFileOpener
{
	void Open(AssetFile file);
}



public sealed class FileBrowserService(
	ILogger<FileBrowserService> logger,
	IDirectoryOverviewPresenter directoryOverviewPresenter,
	IProjectSessionProvider sessionProvider,
	IEditorLogger editorLogger
) : IFileBrowserService, IDisposable
{
	private readonly Dictionary<string, IAssetFileOpener> _assetFileOpeners = [];

	private FileSystemWatcher? FileSystemWatcher { get; set; }
	private ProjectId? ProjectId { get; set; }


	public void AddAssetFileOpener(string discriminator, IAssetFileOpener assetFileOpener)
	{
		if (_assetFileOpeners.TryGetValue(discriminator, out var existingFileOpener))
		{
			logger.LogWarning(
				"{New} overwrites {Old} as AssetFileOpener for {Discriminator}",
				assetFileOpener.GetType(),
				existingFileOpener.GetType(),
				discriminator
			);
		}

		_assetFileOpeners[discriminator] = assetFileOpener;
	}


	public void ShowProject(ProjectId projectId)
	{
		ProjectId = projectId;
		ShowProjectTree(projectId);

		FileSystemWatcher?.Dispose();

		var projectDirectory = projectId.ProjectFilePath.ParentDirectory;

		FileSystemWatcher =
			new FileSystemWatcher(projectDirectory.PathExport)
			{
				IncludeSubdirectories = true,
				EnableRaisingEvents = true,
				NotifyFilter =
					NotifyFilters.DirectoryName |
					NotifyFilters.FileName |
					NotifyFilters.LastWrite |
					NotifyFilters.Size
			};

		FileSystemWatcher.Changed += directoryOverviewPresenter.ChangeAtPath;
		FileSystemWatcher.Created += directoryOverviewPresenter.AddPath;
		FileSystemWatcher.Deleted += directoryOverviewPresenter.RemovePath;
		FileSystemWatcher.Renamed += directoryOverviewPresenter.RenamePath;
		FileSystemWatcher.Error += (_, e) => logger.LogError(e.GetException(), "File watcher error");
	}


	public void OpenFile(IAbsoluteFilePath filePath)
	{
		var session = sessionProvider.Current;
		if (session == null)
		{
			editorLogger.LogError(
				"Unable to open file",
				"The project is not loaded yet."
			);
			return;
		}

		var assetFile = session.Assets.Files
			.FirstOrDefault(x => x.FilePath == filePath.PathExport);

		if (assetFile == null)
		{
			logger.LogInformation("{Display} is not an asset", filePath.PathDisplay);
			return;
		}

		if (_assetFileOpeners.TryGetValue(assetFile.Discriminator, out var assetFileOpener))
		{
			assetFileOpener.Open(assetFile);
			return;
		}

		logger.LogInformation(
			"No opener for asset type {Discriminator}",
			assetFile.Discriminator
		);
	}


	public void Dispose() => FileSystemWatcher?.Dispose();


	private void ShowProjectTree(ProjectId projectId) =>
		directoryOverviewPresenter.ChangeRootDirectory(projectId.ProjectFilePath.ParentDirectory);
}
