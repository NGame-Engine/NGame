using System.Xml;
using System.Xml.Linq;
using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Projects;



/// <summary>
/// A project of a game. The file path is absolute.
/// </summary>
public sealed record SolutionProject(string FilePath, bool ProducesExecutable)
{
	public string Name => Path.GetFileNameWithoutExtension(FilePath);
}



/// <summary>
/// The projects a game consists of, and the directory they live in. A single
/// project counts as a solution that contains one project.
/// </summary>
public sealed record SolutionLayout(string FilePath, IReadOnlyList<SolutionProject> Projects)
{
	/// <summary>
	/// The directory the game's files are in. This is what the editor browses
	/// and where it looks for the files that describe assets.
	/// </summary>
	public string Directory => Path.GetDirectoryName(FilePath)!;


	/// <summary>
	/// The one project that produces an executable, if there is exactly one.
	/// A game built for one platform has a single project like that.
	/// </summary>
	public SolutionProject? OnlyExecutableProject =>
		Projects.Count(x => x.ProducesExecutable) == 1
			? Projects.Single(x => x.ProducesExecutable)
			: null;


	/// <summary>
	/// Finds a project by a path that is absolute or relative to the solution,
	/// which is how the editor stores the chosen project.
	/// </summary>
	public SolutionProject? FindProject(string filePath)
	{
		var absolutePath = Path.GetFullPath(Path.Combine(Directory, filePath));

		return Projects.FirstOrDefault(x =>
			string.Equals(x.FilePath, absolutePath, StringComparison.OrdinalIgnoreCase)
		);
	}


	/// <summary>
	/// Turns a project path into the form the editor stores it in, so a game
	/// keeps its settings when the directory it lives in moves.
	/// </summary>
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
