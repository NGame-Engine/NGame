using Microsoft.Extensions.Logging;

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
	ILogger<FileBrowserDropService> logger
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
}
