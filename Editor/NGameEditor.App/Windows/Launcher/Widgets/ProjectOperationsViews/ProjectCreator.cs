using System;
using System.Diagnostics;
using System.Threading.Tasks;
using NGameEditor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGameEditor.App.Windows.Launcher.Widgets.ProjectOperationsViews;



public interface IProjectCreator
{
	Task<SolutionId> CreateProject();
}



public class ProjectCreator(
	ILauncherWindow launcherWindow
) : IProjectCreator
{
	public async Task<SolutionId> CreateProject()
	{
		var filePaths = await launcherWindow.AskUserToPickFolder(
			new OpenFolderOptions
			{
				Title = "Select folder",
				AllowMultiple = false,
				SuggestedStartLocation = null
			}
		);

		if (filePaths.Count == 0) throw new NotImplementedException();

		var projectParentFolder = filePaths[0];
		const string projectName = "UI-Created";

		return CreateProject(projectParentFolder, projectName);
	}


	private SolutionId CreateProject(IAbsoluteDirectoryPath directory, string name)
	{
		using var listTemplatesProcess = new Process();
		listTemplatesProcess.StartInfo = new ProcessStartInfo
		{
			FileName = "dotnet new list ngame",
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true
		};

		listTemplatesProcess.Start();
		var listTemplatesOutput = listTemplatesProcess.StandardOutput.ReadToEnd();
		listTemplatesProcess.WaitForExit();

		if (listTemplatesOutput.Contains("NGame Project") == false)
		{
			throw new InvalidOperationException("NGame Project template not installed");
		}


		using var creationProcess = new Process();
		creationProcess.StartInfo = new ProcessStartInfo
		{
			FileName = $"dotnet new ngame -n {name}",
			WorkingDirectory = directory.PathExport,
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true
		};

		creationProcess.Start();
		var createOutput = creationProcess.StandardOutput.ReadToEnd();
		creationProcess.WaitForExit();

		const string successString = "The template \"NGame Project\" was created successfully.";
		if (createOutput.Contains(successString) == false)
		{
			throw new InvalidOperationException($"Unable to create project: {createOutput}");
		}

		var solutionFolder = directory.CombineDirectory(name);
		var solutionFile = solutionFolder.CombineFile($"{name}.sln");
		return new SolutionId(solutionFile);
	}
}
