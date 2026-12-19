using System.IO;
using Singulink.IO;

namespace NGame.Editor.App.Shared;



public static class FileHelper
{
	public static void SaveFileContentViaIntermediate(string content, IAbsoluteFilePath filePath)
	{
		var temporaryPath = filePath.ParentDirectory.CombineFile($"{filePath.Name}_TEMP");

		File.WriteAllText(temporaryPath.PathExport, content);
		File.Move(temporaryPath.PathExport, filePath.PathExport, true);
	}
}
