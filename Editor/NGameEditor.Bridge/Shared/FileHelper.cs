using Singulink.IO;

namespace NGameEditor.Bridge.Shared;



public static class FileHelper
{
	public static void SaveFileContentViaIntermediate(string content, string filePath)
	{
		var directory = Path.GetDirectoryName(filePath)!;
		var fileName = Path.GetFileName(filePath);

		var underscoreFileName = $"_{fileName}";
		var fullUnderscoreFileName = Path.Combine(directory, underscoreFileName);

		File.WriteAllText(fullUnderscoreFileName, content);
		File.Move(fullUnderscoreFileName, filePath, true);
	}


	public static void SaveFileContentViaIntermediate(string content, IAbsoluteFilePath filePath)
	{
		var directory = filePath.ParentDirectory;
		var fileName = filePath.Name;

		var tempFileName = $"{fileName}_TEMP";
		var fullUnderscoreFileName = directory.CombineFile(tempFileName);

		File.WriteAllText(fullUnderscoreFileName.PathExport, content);
		File.Move(fullUnderscoreFileName.PathExport, filePath.PathExport, true);
	}
}
