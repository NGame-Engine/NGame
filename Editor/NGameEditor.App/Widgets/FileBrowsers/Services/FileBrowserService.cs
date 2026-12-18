using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Windows.SolutionEditor.Data;
using Singulink.IO;

namespace NGameEditor.App.Widgets.FileBrowsers.Services;



public interface IFileBrowserService
{
	void AddAssetFileOpener(string discriminator, IAssetFileOpener assetFileOpener);
	void ShowProject(SolutionConfig solutionConfig);
	Task OpenFile(IAbsoluteFilePath filePath);
	AssetFileInfo? GetAssetFileInfo(Guid id);
}



public static class EditorAssetConventions
{
	public static string AssetFileEnding => ".ngasset";
}



public class AssetJsonModel
{
	public Guid Id { get; init; }

	[JsonPropertyName("$asset")] public required string Discriminator { get; init; }
}



public record AssetFileInfo(Guid Id, IAbsoluteFilePath FilePath);



public interface IAssetFileOpener
{
	Task Open(FileStream fileStream, IAbsoluteFilePath filePath);
}



public sealed class FileBrowserService(
	ILogger<FileBrowserService> logger,
	IDirectoryOverviewPresenter directoryOverviewPresenter
) : IFileBrowserService, IDisposable
{
	private readonly Dictionary<string, IAssetFileOpener> _assetFileOpeners = [];
	private readonly List<AssetFileInfo> _assetFileInfos = [];

	private FileSystemWatcher? FileSystemWatcher { get; set; }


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


	public void ShowProject(SolutionConfig solutionConfig)
	{
		Task.Run(() => ShowProjectTask(solutionConfig));
	}


	private async Task ShowProjectTask(SolutionConfig solutionConfig)
	{
		FileSystemWatcher?.Dispose();

		var projectId = solutionConfig.SolutionId;
		var solutionDirectory = projectId.SolutionFilePath.ParentDirectory;

		await UpdateAssetFileInfos(solutionDirectory);

		directoryOverviewPresenter.ChangeRootDirectory(solutionDirectory);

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

		FileSystemWatcher.Changed += directoryOverviewPresenter.ChangeAtPath;
		FileSystemWatcher.Created += directoryOverviewPresenter.AddPath;
		FileSystemWatcher.Deleted += directoryOverviewPresenter.RemovePath;
		FileSystemWatcher.Renamed += directoryOverviewPresenter.RenamePath;
		FileSystemWatcher.Error += (_, e) => throw e.GetException();
	}


	public async Task OpenFile(IAbsoluteFilePath filePath)
	{
		if (!filePath.Exists)
		{
			logger.LogInformation("No file at {Display}", filePath.PathDisplay);
			return;
		}

		var isAssetFilePath = filePath.PathExport.EndsWith(EditorAssetConventions.AssetFileEnding);
		if (!isAssetFilePath)
		{
			logger.LogInformation("{Display} is not an Asset", filePath.PathDisplay);
			return;
		}


		await using var fileStream = File.OpenRead(filePath.PathExport);
		var asset = await JsonSerializer.DeserializeAsync<AssetJsonModel>(fileStream);
		fileStream.Position = 0;
		var discriminator = asset!.Discriminator;

		if (_assetFileOpeners.TryGetValue(discriminator, out var assetFileOpener))
		{
			await assetFileOpener.Open(fileStream, filePath);
		}
	}


	public AssetFileInfo? GetAssetFileInfo(Guid id) =>
		_assetFileInfos.FirstOrDefault(x => x.Id == id);


	private async Task UpdateAssetFileInfos(IAbsoluteDirectoryPath solutionDirectory)
	{
		_assetFileInfos.Clear();

		var getFileInfoTasks =
			solutionDirectory
				.GetChildFiles(
					$"*{EditorAssetConventions.AssetFileEnding}",
					new SearchOptions { Recursive = true }
				)
				.Select(async filePath =>
					{
						await using var fileStream = File.OpenRead(filePath.PathExport);
						var asset = await JsonSerializer.DeserializeAsync<AssetJsonModel>(fileStream);
						return new AssetFileInfo(asset!.Id, filePath);
					}
				);

		var assetFileInfos = await Task.WhenAll(getFileInfoTasks);
		_assetFileInfos.AddRange(assetFileInfos);
	}


	void IDisposable.Dispose() => FileSystemWatcher?.Dispose();
}
