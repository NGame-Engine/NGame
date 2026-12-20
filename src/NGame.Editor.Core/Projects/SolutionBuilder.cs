using ErrorOr;
using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Projects;



public interface ISolutionBuilder
{
	Task<ErrorOr<IReadOnlyList<string>>> Build(
		IReadOnlyList<string> projectFilePaths,
		Action<string> log,
		CancellationToken ct = default
	);
}



internal sealed class SolutionBuilder : ISolutionBuilder
{
	private const string Configuration = "Debug";


	public async Task<ErrorOr<IReadOnlyList<string>>> Build(
		IReadOnlyList<string> projectFilePaths,
		Action<string> log,
		CancellationToken ct = default
	)
	{
		var assemblyPaths = new List<string>();

		foreach (var projectFilePath in projectFilePaths)
		{
			var result = await BuildProject(projectFilePath, log, ct);

			if (!result.IsError)
			{
				assemblyPaths.Add(result.Value);
				continue;
			}

			var errorTitles = result.Errors.Select(error => error.Code);
			var errorTitlesString = string.Join(Environment.NewLine, errorTitles);
			log($"{Path.GetFileName(projectFilePath)}: {errorTitlesString}");
		}

		if (assemblyPaths.Count == 0)
		{
			return Error.Failure(
				"No project of the solution could be built",
				string.Join(Environment.NewLine, projectFilePaths)
			);
		}

		return assemblyPaths;
	}


	private static async Task<ErrorOr<string>> BuildProject(
		string projectFilePath,
		Action<string> log,
		CancellationToken ct
	)
	{
		if (!File.Exists(projectFilePath))
		{
			return Error.Failure($"There is no project at '{projectFilePath}'");
		}

		var projectDirectory = Path.GetDirectoryName(projectFilePath)!;

		var build = await DotNetProcess.Run(
			["build", projectFilePath, "-c", Configuration, "--nologo"],
			projectDirectory,
			log,
			ct
		);

		if (!build.IsSuccess)
		{
			return Error.Failure("Project build failed", build.Output);
		}

		var targetPath = await DotNetProcess.Run(
			[
				"msbuild", projectFilePath,
				"-getProperty:TargetPath",
				$"-p:Configuration={Configuration}",
				"-nologo"
			],
			projectDirectory,
			_ => { },
			ct
		);

		if (!targetPath.IsSuccess)
		{
			return Error.Failure("Unable to read the project output path",
				targetPath.Output);
		}

		var assemblyPath = targetPath.Output.Trim();

		if (!File.Exists(assemblyPath))
		{
			return Error.Failure($"The build produced no assembly at '{assemblyPath}'");
		}

		return assemblyPath;
	}
}
