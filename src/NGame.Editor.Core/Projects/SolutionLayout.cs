using System.Xml;
using System.Xml.Linq;
using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Projects;



public sealed record SolutionProject(string FilePath, bool ProducesExecutable)
{
	public string Name => Path.GetFileNameWithoutExtension(FilePath);
}



public sealed record SolutionLayout(string FilePath, IReadOnlyList<SolutionProject> Projects)
{
	public string Directory => Path.GetDirectoryName(FilePath)!;


	public SolutionProject? OnlyExecutableProject =>
		Projects.Count(x => x.ProducesExecutable) == 1
			? Projects.Single(x => x.ProducesExecutable)
			: null;


	public SolutionProject? FindProject(string filePath)
	{
		var absolutePath = Path.GetFullPath(Path.Combine(Directory, filePath));

		return Projects.FirstOrDefault(x =>
			string.Equals(x.FilePath, absolutePath, StringComparison.OrdinalIgnoreCase)
		);
	}


	public string ToStoredPath(SolutionProject project) =>
		Path.GetRelativePath(Directory, project.FilePath);
}



public interface ISolutionLayoutReader
{
	Task<Result<SolutionLayout>> Read(
		string solutionFilePath,
		Action<string> log,
		CancellationToken ct = default
	);
}



internal sealed class SolutionLayoutReader : ISolutionLayoutReader
{
	private const string ProjectExtension = ".csproj";


	public async Task<Result<SolutionLayout>> Read(
		string solutionFilePath,
		Action<string> log,
		CancellationToken ct = default
	)
	{
		var absolutePath = Path.GetFullPath(solutionFilePath);

		// A game that targets one platform needs no solution, so a project
		// stands for a solution that holds only itself.
		if (Path.GetExtension(absolutePath) == ProjectExtension)
		{
			return Result.Success(Create(absolutePath, [absolutePath]));
		}

		var listResult = await ListProjectFilePaths(absolutePath, log, ct);
		if (!listResult.TryGetValue(out var projectFilePaths))
		{
			return Result.Error(listResult.Errors);
		}

		return Result.Success(Create(absolutePath, projectFilePaths));
	}


	private static SolutionLayout Create(
		string layoutFilePath,
		IEnumerable<string> projectFilePaths
	) =>
		new(
			layoutFilePath,
			projectFilePaths
				.Select(x => new SolutionProject(x, ProducesExecutable(x)))
				.ToList()
		);


	private static async Task<Result<IReadOnlyList<string>>> ListProjectFilePaths(
		string solutionFilePath,
		Action<string> log,
		CancellationToken ct
	)
	{
		var solutionDirectory = Path.GetDirectoryName(solutionFilePath)!;

		var list = await DotNetProcess.Run(
			["sln", solutionFilePath, "list"],
			solutionDirectory,
			log,
			ct
		);

		if (!list.IsSuccess)
		{
			return Result.Error("Unable to read the projects of the solution", list.Output);
		}

		var projectFilePaths = list.Output
			.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Where(x => x.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
			.Select(x => Path.GetFullPath(Path.Combine(solutionDirectory, x)))
			.ToList();

		if (projectFilePaths.Count == 0)
		{
			return Result.Error(
				$"The solution '{solutionFilePath}' contains no project",
				list.Output
			);
		}

		return Result.Success<IReadOnlyList<string>>(projectFilePaths);
	}


	private static bool ProducesExecutable(string projectFilePath)
	{
		try
		{
			var outputType = XDocument
				.Load(projectFilePath)
				.Descendants()
				.FirstOrDefault(x => x.Name.LocalName == "OutputType")
				?.Value.Trim();

			return outputType is "Exe" or "WinExe";
		}
		catch (Exception e) when (e is IOException or XmlException)
		{
			return false;
		}
	}
}
