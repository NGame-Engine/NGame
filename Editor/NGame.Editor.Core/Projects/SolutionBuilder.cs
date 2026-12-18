using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Projects;



public interface ISolutionBuilder
{
	/// <summary>
	/// Builds the given projects and returns the assemblies they produced. A
	/// project that fails to build is reported through the log, so one project
	/// that cannot build on this machine does not stop the others.
	/// </summary>
	Task<Result<IReadOnlyList<string>>> Build(
		IReadOnlyList<string> projectFilePaths,
		Action<string> log,
		CancellationToken ct = default
	);
}



internal sealed class SolutionBuilder : ISolutionBuilder
{
	private const string Configuration = "Debug";


	public async Task<Result<IReadOnlyList<string>>> Build(
		IReadOnlyList<string> projectFilePaths,
		Action<string> log,
		CancellationToken ct = default
	)
	{
		var assemblyPaths = new List<string>();

		foreach (var projectFilePath in projectFilePaths)
		{
			var result = await BuildProject(projectFilePath, log, ct);

			if (result.TryGetValue(out var assemblyPath))
			{
				assemblyPaths.Add(assemblyPath);
				continue;
			}

			log($"{Path.GetFileName(projectFilePath)}: {result.CombineErrorTitles()}");
		}

		if (assemblyPaths.Count == 0)
		{
			return Result.Error(
				"No project of the solution could be built",
				string.Join(Environment.NewLine, projectFilePaths)
			);
		}

		return Result.Success<IReadOnlyList<string>>(assemblyPaths);
	}


	private static async Task<Result<string>> BuildProject(
		string projectFilePath,
		Action<string> log,
		CancellationToken ct
	)
	{
		if (!File.Exists(projectFilePath))
		{
			return Result.Error($"There is no project at '{projectFilePath}'");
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
			return Result.Error("Project build failed", build.Output);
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
			return Result.Error("Unable to read the project output path", targetPath.Output);
		}

		var assemblyPath = targetPath.Output.Trim();

		return File.Exists(assemblyPath)
			? Result.Success(assemblyPath)
			: Result.Error($"The build produced no assembly at '{assemblyPath}'");
	}
}
