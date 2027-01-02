using ErrorOr;
using Microsoft.Extensions.Logging;

namespace NGame.Editor.Core.Projects;



public interface ISolutionBuilder
{
	Task<ErrorOr<IReadOnlyList<string>>> Build(
		IReadOnlyList<string> projectFilePaths,
		CancellationToken ct = default
	);
}



internal sealed class SolutionBuilder(
	ILogger<SolutionBuilder> logger,
	DotNetProcess dotNetProcess
) : ISolutionBuilder
{
	private const string Configuration = "Debug";


	public async Task<ErrorOr<IReadOnlyList<string>>> Build(
		IReadOnlyList<string> projectFilePaths,
		CancellationToken ct = default
	)
	{
		var assemblyPaths = new List<string>();

		foreach (var projectFilePath in projectFilePaths)
		{
			await BuildProject(projectFilePath, ct)
				.ThenDo(assemblyPaths.Add)
				.ElseDo(errors =>
				{
					var errorTitles = errors.Select(error => error.Code);
					logger.LogError(
						"{GetFileName}: {ErrorTitlesString}",
						Path.GetFileName(projectFilePath),
						string.Join(Environment.NewLine, errorTitles)
					);
				});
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


	private async Task<ErrorOr<string>> BuildProject(
		string projectFilePath,
		CancellationToken ct
	)
	{
		if (!File.Exists(projectFilePath))
		{
			return Error.Failure($"There is no project at '{projectFilePath}'");
		}

		var projectDirectory = Path.GetDirectoryName(projectFilePath)!;

		var build = await dotNetProcess.Run(
			["build", projectFilePath, "-c", Configuration, "--nologo"],
			projectDirectory,
			ct
		);

		if (!build.IsSuccess)
		{
			return Error.Failure("Project build failed", build.Output);
		}

		var targetPath = await dotNetProcess.Run(
			[
				"msbuild", projectFilePath,
				"-getProperty:TargetPath",
				$"-p:Configuration={Configuration}",
				"-nologo",
			],
			projectDirectory,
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
