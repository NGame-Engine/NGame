using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.NGameAvalonia;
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

	private FileSystemWatcher? _watcher;
	private IDisposable? _watcherSubscription;
	private IDisposable? _sessionSubscription;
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
		_sessionSubscription?.Dispose();
		_sessionSubscription = sessionProvider.CurrentChanged
			.Where(session => session != null)
			.Subscribe(_ =>
			{
				if (SolutionId is { } id) ShowSolutionTree(id);
			});

		_watcher?.Dispose();
		_watcherSubscription?.Dispose();

		var solutionDirectory = solutionId.SolutionFilePath.ParentDirectory;

		var watcher = new FileSystemWatcher(solutionDirectory.PathExport)
		{
			IncludeSubdirectories = true,
			NotifyFilter =
				NotifyFilters.DirectoryName |
				NotifyFilters.FileName |
				NotifyFilters.LastWrite |
				NotifyFilters.Size
		};

		watcher.Error += (_, e) => logger.LogError(e.GetException(), "File watcher error");

		// Watcher events arrive on a thread-pool thread; the presenter mutates
		// observable collections, so marshal them onto the UI thread.
		_watcherSubscription = ObserveWatcher(watcher)
			.ObserveOn(UiThreadScheduler.Capture())
			.Subscribe(RouteToPresenter);

		_watcher = watcher;
		watcher.EnableRaisingEvents = true;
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
		_sessionSubscription?.Dispose();
		_watcherSubscription?.Dispose();
		_watcher?.Dispose();
	}


	private static IObservable<FileSystemEventArgs> ObserveWatcher(FileSystemWatcher watcher)
	{
		var changed = Observable
			.FromEventPattern<FileSystemEventHandler, FileSystemEventArgs>(
				h => watcher.Changed += h, h => watcher.Changed -= h)
			.Select(x => x.EventArgs);

		var created = Observable
			.FromEventPattern<FileSystemEventHandler, FileSystemEventArgs>(
				h => watcher.Created += h, h => watcher.Created -= h)
			.Select(x => x.EventArgs);

		var deleted = Observable
			.FromEventPattern<FileSystemEventHandler, FileSystemEventArgs>(
				h => watcher.Deleted += h, h => watcher.Deleted -= h)
			.Select(x => x.EventArgs);

		var renamed = Observable
			.FromEventPattern<RenamedEventHandler, RenamedEventArgs>(
				h => watcher.Renamed += h, h => watcher.Renamed -= h)
			.Select(x => (FileSystemEventArgs)x.EventArgs);

		return changed.Merge(created).Merge(deleted).Merge(renamed);
	}


	private void RouteToPresenter(FileSystemEventArgs e)
	{
		switch (e.ChangeType)
		{
			case WatcherChangeTypes.Created:
				directoryOverviewPresenter.AddPath(this, e);
				break;
			case WatcherChangeTypes.Deleted:
				directoryOverviewPresenter.RemovePath(this, e);
				break;
			case WatcherChangeTypes.Changed:
				directoryOverviewPresenter.ChangeAtPath(this, e);
				break;
			case WatcherChangeTypes.Renamed:
				directoryOverviewPresenter.RenamePath(this, (RenamedEventArgs)e);
				break;
		}
	}


	private void ShowSolutionTree(SolutionId solutionId) =>
		directoryOverviewPresenter.ChangeRootDirectory(solutionId.SolutionFilePath.ParentDirectory);
}
