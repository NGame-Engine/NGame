using Microsoft.Extensions.Logging;
using NGame.Editor.App.Solutions;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Projects;
using NGame.Tooling;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



public interface IFileBrowserDropService
{
	void DropFiles(
		IReadOnlyList<string> sourceFilePaths,
		string destinationDirectory,
		bool move
	);
}



public sealed class FileBrowserDropService(
	ILogger<FileBrowserDropService> logger,
	ISolutionSessionProvider? sessionProvider = null
) : IFileBrowserDropService
{
	public void DropFiles(
		IReadOnlyList<string> sourceFilePaths,
		string destinationDirectory,
		bool move
	)
	{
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

				Directory.CreateDirectory(destinationDirectory);

				if (move)
				{
					File.Move(sourcePath, destinationPath, true);
				}
				else
				{
					File.Copy(sourcePath, destinationPath, true);
				}

				EnsureSidecar(destinationPath, destinationDirectory);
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
	}


	private void EnsureSidecar(string destinationPath, string destinationDirectory)
	{
		var session = sessionProvider?.Current;
		if (session == null) return;

		var extension = Path.GetExtension(destinationPath);
		if (string.IsNullOrEmpty(extension)) return;

		var discriminator = session.Plugins.FindAssetDiscriminatorForExtension(extension);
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
