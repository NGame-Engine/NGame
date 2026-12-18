using System;
using NGame.Editor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGame.Editor.App.Shared;



public interface ISpecialDirectoryProvider
{
	IAbsoluteDirectoryPath GetUserDirectory();
	IAbsoluteDirectoryPath GetSolutionSubfolder(SolutionId solutionId);
}



public class SpecialDirectoryProvider : ISpecialDirectoryProvider
{
	public IAbsoluteDirectoryPath GetUserDirectory()
	{
		var appDataFolder = Environment.GetFolderPath(
			Environment.SpecialFolder.ApplicationData,
			Environment.SpecialFolderOption.Create
		);

		var nGameEditorPath = DirectoryPath
			.ParseAbsolute(appDataFolder)
			.CombineDirectory("NGameEditor");

		nGameEditorPath.Create();

		return nGameEditorPath;
	}


	public IAbsoluteDirectoryPath GetSolutionSubfolder(SolutionId solutionId)
	{
		var solutionFilePath = solutionId.SolutionFilePath.PathExport;
		var subfolderIdentifier = $"{GetStableHashCode(solutionFilePath)}";

		var solutionSubfolder = GetUserDirectory()
			.CombineDirectory("Solutions")
			.CombineDirectory(subfolderIdentifier);

		solutionSubfolder.Create();

		return solutionSubfolder;
	}


	private static int GetStableHashCode(string input)
	{
		unchecked
		{
			int hash1 = 5381;
			int hash2 = hash1;

			for (int i = 0; i < input.Length && input[i] != '\0'; i += 2)
			{
				hash1 = ((hash1 << 5) + hash1) ^ input[i];
				if (i == input.Length - 1 || input[i + 1] == '\0') break;


				hash2 = ((hash2 << 5) + hash2) ^ input[i + 1];
			}

			return hash1 + (hash2 * 1566083941);
		}
	}
}
