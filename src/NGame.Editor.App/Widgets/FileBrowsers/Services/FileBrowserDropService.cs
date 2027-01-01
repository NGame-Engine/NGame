using Microsoft.Extensions.Logging;
using NGame.Editor.App.Solutions;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Projects;
using NGame.Tooling;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public interface IFileBrowserDropService
{
	Task DropFilesAsync(
		IReadOnlyList<string> sourceFilePaths,
		string destinationDirectory,
		bool move
	);
}



public sealed class FileBrowserDropService(
	ILogger<FileBrowserDropService> logger,
	ISolutionSessionProvider? sessionProvider = null,
	IFileOverwriteConfirmation? overwriteConfirmation = null,
	IEditorHistory? history = null,
	IFileMoveBackConfirmation? moveBackConfirmation = null
) : IFileBrowserDropService
{
	public async Task DropFilesAsync(
		IReadOnlyList<string> sourceFilePaths,
		string destinationDirectory,
		bool move
	)
	{
		var operations = new List<(string SourcePath, string DestinationPath)>();

		foreach (var sourceFilePath in sourceFilePaths)
		{
			try
			{
				var sourcePath = Path.GetFullPath(sourceFilePath);
				if (!File.Exists(sourcePath)) continue;

				var destinationPath = Path.GetFullPath(
					Path.Combine(destinationDirectory, Path.GetFileName(sourcePath))
				);

				if (string.Equals(
					sourcePath,
					destinationPath,
					StringComparison.OrdinalIgnoreCase
				)) continue;

				operations.Add((sourcePath, destinationPath));
			}
			catch (Exception e) when (e is IOException or UnauthorizedAccessException)
			{
				logger.LogError(
					e,
					"Unable to drop {SourcePath} into {DestinationDirectory}",
					sourceFilePath,
					destinationDirectory
				);
			}
		}

		var existingDestinations = operations
			.Where(operation => File.Exists(operation.DestinationPath))
			.Select(operation => operation.DestinationPath)
			.ToArray();

		if (existingDestinations.Length > 0)
		{
			if (overwriteConfirmation == null) return;

			var confirmed = await overwriteConfirmation.ConfirmOverwriteAsync(
				existingDestinations
			);
			if (!confirmed) return;
		}

		var cache = history != null ? new FileDropUndoCache() : null;
		var records = new List<DroppedFileRecord>();
		var session = sessionProvider?.Current;
		var projectRoot = session?.Layout.Directory;

		foreach (var (sourcePath, destinationPath) in operations)
		{
			try
			{
				var destinationExisted = File.Exists(destinationPath);
				var sidecarPath = destinationPath + AssetFileConventions.SidecarSuffix;
				var sidecarExistedBefore = File.Exists(sidecarPath);
				string? droppedBackupPath = null;
				string? destinationBackupPath = null;

				if (cache != null)
				{
					droppedBackupPath = cache.Backup(sourcePath);
					if (destinationExisted)
					{
						destinationBackupPath = cache.Backup(destinationPath);
					}
				}

				Directory.CreateDirectory(destinationDirectory);

				if (move)
				{
					File.Move(sourcePath, destinationPath, true);
				}
				else
				{
					File.Copy(sourcePath, destinationPath, true);
				}

				try
				{
					EnsureSidecar(destinationPath, destinationDirectory);
				}
				catch (Exception e) when (e is IOException or UnauthorizedAccessException)
				{
					logger.LogError(
						e,
						"Unable to create sidecar for {DestinationPath}",
						destinationPath
					);
				}

				if (cache != null)
				{
					var sidecarExistsAfter = File.Exists(sidecarPath);
					var sidecarCreated = !sidecarExistedBefore && sidecarExistsAfter;
					string? sidecarBackupPath = null;

					if (sidecarExistsAfter)
					{
						try
						{
							sidecarBackupPath = cache.Backup(sidecarPath);
						}
						catch (Exception e) when (e is IOException or UnauthorizedAccessException)
						{
							logger.LogError(
								e,
								"Unable to back up sidecar {SidecarPath}",
								sidecarPath
							);
						}
					}

					var sourceOutsideProject =
						projectRoot == null || !IsWithin(sourcePath, projectRoot);

					records.Add(
						new DroppedFileRecord(
							sourcePath,
							destinationPath,
							move,
							sourceOutsideProject,
							destinationExisted,
							destinationBackupPath,
							sidecarExistedBefore,
							sidecarCreated,
							sidecarPath,
							sidecarBackupPath,
							droppedBackupPath!
						)
					);
				}
			}
			catch (Exception e) when (e is IOException or UnauthorizedAccessException)
			{
				logger.LogError(
					e,
					"Unable to drop {SourcePath} into {DestinationDirectory}",
					sourcePath,
					destinationDirectory
				);
			}
		}

		if (cache != null)
		{
			if (records.Count > 0)
			{
				history!.RecordFileOperation(
					move ? "Move Files" : "Copy Files",
					new FileDropHistoryOperation(
						records,
						cache,
						moveBackConfirmation,
						sessionProvider,
						logger
					)
				);
			}
			else
			{
				cache.Dispose();
			}
		}
	}


	private void EnsureSidecar(string destinationPath, string destinationDirectory)
	{
		var session = sessionProvider?.Current;
		if (session == null) return;

		var extension = Path.GetExtension(destinationPath);
		if (string.IsNullOrEmpty(extension)) return;

		var discriminator = session.Types.FindAssetDiscriminatorForExtension(extension);
		if (discriminator == null) return;

		var project = FindProject(session.Layout, destinationDirectory);
		var root = project != null
			? Path.GetDirectoryName(project.FilePath)!
			: session.Layout.Directory;
		var packName = project?.Name ?? Path.GetFileNameWithoutExtension(session.Layout.FilePath);
		var sidecarPath =
			Path.GetRelativePath(
				root,
				destinationPath + AssetFileConventions.SidecarSuffix
			)
			.Replace(Path.DirectorySeparatorChar, '/');

		AssetSidecarGenerator.CreateMissing(
			root,
			packName,
			[new AssetSidecarRequest(sidecarPath, discriminator)]
		);
	}


	private static SolutionProject? FindProject(
		SolutionLayout layout,
		string destinationDirectory
	)
	{
		var destination = Path.GetFullPath(destinationDirectory);

		return layout
			.Projects
			.Select(project => new
			{
				Project = project,
				Directory = Path.GetFullPath(Path.GetDirectoryName(project.FilePath)!),
			})
			.Where(x => IsWithin(destination, x.Directory))
			.OrderByDescending(x => x.Directory.Length)
			.Select(x => x.Project)
			.FirstOrDefault();
	}


	private static bool IsWithin(string path, string directory)
	{
		var relativePath = Path.GetRelativePath(directory, path);
		return relativePath == "." ||
			(!relativePath.StartsWith("..", StringComparison.Ordinal) &&
				!Path.IsPathRooted(relativePath));
	}
}
