using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Projects;



public interface IProjectBuilder
{
	/// <summary>
	/// Builds the project and returns the path of the assembly it produced.
	/// </summary>
	Task<Result<string>> Build(
		string projectFilePath,
		Action<string> log,
		CancellationToken ct = default
	);
}



internal sealed class ProjectBuilder : IProjectBuilder
{
	private const string Configuration = "Debug";


	public async Task<Result<string>> Build(
		string projectFilePath,
		Action<string> log,
		CancellationToken ct = default
	)
	{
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
