using System.IO.Compression;
using Microsoft.Build.Framework;

namespace NGame.Engine.MsBuildTasks;



/// <summary>
/// This task is currently not built and packaged.
/// Instead, this file serves as an easier way to edit the task in an editor
/// (making use of auto-completion etc. in .cs files)
/// before simply copy-pasting the code to build/NGame.Engine.props.
/// </summary>
public class NgAssetsCreatePackTask : Microsoft.Build.Utilities.Task
{
	[Required] public ITaskItem[] Assets { get; set; } = null!;
	[Required] public string FileName { get; set; } = null!;


	public override bool Execute()
	{
		void CopyFileToZipArchive(
			string fileSourcePath,
			ZipArchive zipArchive,
			string targetFilePath
		)
		{
			using var sourceStream = File.OpenRead(fileSourcePath);
			var targetPath = targetFilePath.Replace('\\', '/');
			var zipArchiveEntry = zipArchive.CreateEntry(targetPath);
			using var zipStream = zipArchiveEntry.Open();
			sourceStream.CopyTo(zipStream);
		}


		Directory.CreateDirectory(Path.GetDirectoryName(FileName)!);

		using var fileStream = File.Open(FileName, FileMode.Create);
		using var zipArchive = new ZipArchive(fileStream, ZipArchiveMode.Create);

		foreach (var asset in Assets)
		{
			var jsonFilePath = asset.ItemSpec;
			var dataFilePath = asset.GetMetadata("Data");
			var compiledFilePath = asset.GetMetadata("Compiled");


			if (string.IsNullOrEmpty(dataFilePath))
			{
				CopyFileToZipArchive(jsonFilePath, zipArchive, jsonFilePath);
				continue;
			}


			if (string.IsNullOrEmpty(compiledFilePath))
			{
				CopyFileToZipArchive(jsonFilePath, zipArchive, jsonFilePath);
				CopyFileToZipArchive(dataFilePath, zipArchive, dataFilePath);
				continue;
			}


			var targetDirectory =
				Path.GetDirectoryName(jsonFilePath) ??
				throw new InvalidOperationException("targetDirectory null");

			var dataTargetPath =
				Path.Combine(
					targetDirectory,
					Path.GetFileName(compiledFilePath)
				);

			var jsonTargetPath = $"{dataTargetPath}.ng.json";

			CopyFileToZipArchive(jsonFilePath, zipArchive, jsonTargetPath);
			CopyFileToZipArchive(compiledFilePath, zipArchive, dataTargetPath);
		}


		return Log.HasLoggedErrors == false;
	}
}
