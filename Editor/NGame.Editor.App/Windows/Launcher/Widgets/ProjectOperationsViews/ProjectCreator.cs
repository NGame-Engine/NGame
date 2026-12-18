using System;
using System.Diagnostics;
using System.Threading.Tasks;
using NGame.Editor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGame.Editor.App.Windows.Launcher.Widgets.ProjectOperationsViews;



public interface IProjectCreator
{
	/// <summary>
	/// Creates a game from the template and returns the file to open. The
	/// template produces a single project, which the editor opens directly.
	/// </summary>
	Task<SolutionId> CreateSolution();
}



public class ProjectCreator(
	ILauncherWindow launcherWindow
) : IProjectCreator
{
	private const string TemplateShortName = "ngame.desktop";
	private const string ProjectName = "UI-Created";


	public async Task<SolutionId> CreateSolution()
	{
		var folders = await launcherWindow.AskUserToPickFolder(
			new OpenFolderOptions
			{
				Title = "Select folder",
				AllowMultiple = false,
				SuggestedStartLocation = null
			}
		);

		if (folders.Count == 0)
		{
			throw new InvalidOperationException("No folder selected");
		}

		var output = await RunDotNet(
			["new", TemplateShortName, "-n", ProjectName],
			folders[0].PathExport
		);

		var projectFolder = folders[0].CombineDirectory(ProjectName);
		var projectFile = projectFolder.CombineFile($"{ProjectName}.csproj");

		return projectFile.Exists
			? new SolutionId(projectFile)
			: throw new InvalidOperationException($"Unable to create project: {output}");
	}


	private static async Task<string> RunDotNet(string[] arguments, string workingDirectory)
	{
		using var process = new Process();
		process.StartInfo = new ProcessStartInfo
		{
			FileName = "dotnet",
			WorkingDirectory = workingDirectory,
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};

		foreach (var argument in arguments)
		{
			process.StartInfo.ArgumentList.Add(argument);
		}

		process.Start();
		var output = await process.StandardOutput.ReadToEndAsync();
		var error = await process.StandardError.ReadToEndAsync();
		await process.WaitForExitAsync();

		return $"{output}{error}";
	}
}
