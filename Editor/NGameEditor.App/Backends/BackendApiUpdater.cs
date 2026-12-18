using System;
using System.IO;
using System.Threading.Tasks;
using NGame.Platform.Editor;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using NGameEditor.App.Windows.SolutionEditor.Data;

namespace NGameEditor.App.Backends;



public interface IBackendApiUpdater
{
	event Action Stopped;
	event Action<IBackendIpcApi> Started;
	void StartWatchingSolution(SolutionConfig solutionConfig);
}



public sealed class BackendApiUpdater(
	IBackendRunner backendRunner
) : IDisposable, IBackendApiUpdater
{
	public event Action? Stopped;
	public event Action<IBackendIpcApi>? Started;

	private SolutionConfig? SolutionConfig { get; set; }
	private FileSystemWatcher? FileSystemWatcher { get; set; }
	private bool IsBuilding { get; set; }



	public void StartWatchingSolution(SolutionConfig solutionConfig)
	{
		FileSystemWatcher?.Dispose();

		SolutionConfig = solutionConfig;

		var projectId = solutionConfig.SolutionId;
		var solutionDirectory = projectId.SolutionFilePath.ParentDirectory;

		FileSystemWatcher =
			new FileSystemWatcher(solutionDirectory.PathExport)
			{
				IncludeSubdirectories = true,
				EnableRaisingEvents = true,
				NotifyFilter =
					NotifyFilters.Attributes
					| NotifyFilters.CreationTime
					| NotifyFilters.DirectoryName
					| NotifyFilters.FileName
					| NotifyFilters.LastAccess
					| NotifyFilters.LastWrite
					| NotifyFilters.Security
					| NotifyFilters.Size
			};

		FileSystemWatcher.Changed += ProcessFileChange;
		FileSystemWatcher.Created += ProcessFileChange;
		FileSystemWatcher.Deleted += ProcessFileChange;
		FileSystemWatcher.Renamed += ProcessFileChange;
		FileSystemWatcher.Error += (_, e) => throw e.GetException();

		Task.Run(Build);
	}


	private void ProcessFileChange(object sender, FileSystemEventArgs e)
	{
		if (IsBuilding) return;
		if (e.Name?.EndsWith(EditorAssetConventions.AssetFileEnding) == true) return;

		Task.Run(Build);
	}


	private async Task Build()
	{
		if (backendRunner.GetApi() != null)
		{
			backendRunner.CloseBackend();
			Stopped?.Invoke();
		}

		IsBuilding = true;

		var solutionConfig =
			SolutionConfig ??
			throw new InvalidOperationException("No solution config set");

		await backendRunner.StartBackend(solutionConfig);

		IsBuilding = false;
		var backendIpcApi = backendRunner.GetApi();
		if (backendIpcApi == null) return;

		Started?.Invoke(backendIpcApi);
	}


	public void Dispose()
	{
		FileSystemWatcher?.Dispose();
	}
}
