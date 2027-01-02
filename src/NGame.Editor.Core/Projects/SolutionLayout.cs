using System.Xml;
using System.Xml.Linq;
using ErrorOr;

namespace NGame.Editor.Core.Projects;



public sealed record SolutionProject(string FilePath, bool ProducesExecutable)
{
	public string Name => Path.GetFileNameWithoutExtension(FilePath);
}



public sealed record SolutionLayout(
	string FilePath,
	IReadOnlyList<SolutionProject> Projects
)
{
	public string Directory => Path.GetDirectoryName(FilePath)!;


	public SolutionProject? OnlyExecutableProject =>
		Projects.Count(x => x.ProducesExecutable) == 1
			? Projects.Single(x => x.ProducesExecutable)
			: null;


	public IReadOnlyList<SolutionProject> ExecutableProjects =>
		[.. Projects.Where(x => x.ProducesExecutable)];


	public SolutionProject? FirstExecutableProject =>
		Projects.FirstOrDefault(x => x.ProducesExecutable);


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
	Task<ErrorOr<SolutionLayout>> Read(
		string solutionFilePath,
		CancellationToken ct = default
	);
}



internal sealed class SolutionLayoutReader(
	DotNetProcess dotNetProcess
) : ISolutionLayoutReader
{
	private const string ProjectExtension = ".csproj";


	public async Task<ErrorOr<SolutionLayout>> Read(
		string solutionFilePath,
		CancellationToken ct = default
	)
	{
		var absolutePath = Path.GetFullPath(solutionFilePath);

		// A game that targets one platform needs no solution, so a project
		// stands for a solution that holds only itself.
		if (Path.GetExtension(absolutePath) == ProjectExtension)
		{
			return Create(absolutePath, [absolutePath]);
		}

		var listResult = await ListProjectFilePaths(absolutePath, ct);
		if (listResult.IsError) return listResult.Errors;

		return Create(absolutePath, listResult.Value);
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


	private async Task<ErrorOr<IReadOnlyList<string>>> ListProjectFilePaths(
		string solutionFilePath,
		CancellationToken ct
	)
	{
		var solutionDirectory = Path.GetDirectoryName(solutionFilePath)!;

		var list = await dotNetProcess.Run(
			["sln", solutionFilePath, "list"],
			solutionDirectory,
			ct
		);

		if (!list.IsSuccess)
		{
			return Error.Failure("Unable to read the projects of the solution",
				list.Output);
		}

		var projectFilePaths = list.Output
			.Split('\n',
				StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Where(x => x.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
			.Select(x => Path.GetFullPath(Path.Combine(solutionDirectory, x)))
			.ToList();

		if (projectFilePaths.Count == 0)
		{
			return Error.Failure(
				$"The solution '{solutionFilePath}' contains no project",
				list.Output
			);
		}

		return projectFilePaths;
	}


	private static bool ProducesExecutable(string projectFilePath)
	{
		try
		{
			var outputType = XDocument
				.Load(DotNetProcess.NormalizePath(projectFilePath))
				.Descendants()
				.FirstOrDefault(x => x.Name.LocalName == "OutputType")
				?.Value.Trim();

			return outputType is "Exe" or "WinExe";
		}
		catch (Exception e) when (
			e is IOException or XmlException or UriFormatException
		)
		{
			return false;
		}
	}
}
