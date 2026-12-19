using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Projects;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public interface IFileBrowserService
{
	void AddAssetFileOpener(string discriminator, IAssetFileOpener assetFileOpener);
	void ShowSolution(SolutionId solutionId);
	void OpenFile(IAbsoluteFilePath filePath);
}



public interface IAssetFileOpener
{
	void Open(AssetFile file);
}



public sealed class FileBrowserService(
	ILogger<FileBrowserService> logger,
	IDirectoryOverviewPresenter directoryOverviewPresenter,
	ISolutionSessionProvider sessionProvider,
	IEditorLogger editorLogger
) : IFileBrowserService, IDisposable
{
	private readonly Dictionary<string, IAssetFileOpener> _assetFileOpeners = [];

	private FileSystemWatcher? FileSystemWatcher { get; set; }
	private SolutionId? SolutionId { get; set; }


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


	public void ShowSolution(SolutionId solutionId)
	{
		SolutionId = solutionId;
		ShowSolutionTree(solutionId);

		// The asset types of a file are only known once the solution is loaded.
		sessionProvider.Started -= OnSessionStarted;
		sessionProvider.Started += OnSessionStarted;

		FileSystemWatcher?.Dispose();

		var solutionDirectory = solutionId.SolutionFilePath.ParentDirectory;

		FileSystemWatcher =
			new FileSystemWatcher(solutionDirectory.PathExport)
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
				"The solution is not loaded yet."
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


	public void Dispose()
	{
		sessionProvider.Started -= OnSessionStarted;
		FileSystemWatcher?.Dispose();
	}


	private void OnSessionStarted(ISolutionSession session)
	{
		if (SolutionId is { } solutionId) ShowSolutionTree(solutionId);
	}


	private void ShowSolutionTree(SolutionId solutionId) =>
		directoryOverviewPresenter.ChangeRootDirectory(solutionId.SolutionFilePath.ParentDirectory);
}
