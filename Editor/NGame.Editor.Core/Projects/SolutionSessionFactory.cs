using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Results;
using NGame.Serialization;

namespace NGame.Editor.Core.Projects;



public interface ISolutionSessionFactory
{
	/// <summary>
	/// Builds the game and loads it. <paramref name="mainProjectFilePath"/> is
	/// the project to build, absolute or relative to the solution; without it
	/// every project of the solution is built.
	/// </summary>
	Task<Result<ISolutionSession>> Create(
		string solutionFilePath,
		string? mainProjectFilePath,
		Action<string> log,
		CancellationToken ct = default
	);
}



internal sealed class SolutionSessionFactory(
	ISolutionLayoutReader layoutReader,
	ISolutionBuilder solutionBuilder
) : ISolutionSessionFactory
{
	public async Task<Result<ISolutionSession>> Create(
		string solutionFilePath,
		string? mainProjectFilePath,
		Action<string> log,
		CancellationToken ct = default
	)
	{
		var layoutResult = await layoutReader.Read(solutionFilePath, log, ct);
		if (!layoutResult.TryGetValue(out var layout))
		{
			return Result.Error(layoutResult.Errors);
		}

		var mainProject = ResolveMainProject(layout, mainProjectFilePath, log);

		var projectsToBuild = mainProject is null
			? layout.Projects.Select(x => x.FilePath).ToList()
			: [mainProject.FilePath];

		var buildResult = await solutionBuilder.Build(projectsToBuild, log, ct);
		if (!buildResult.TryGetValue(out var assemblyPaths))
		{
			return Result.Error(buildResult.Errors);
		}

		return Load(layout, mainProject, assemblyPaths, log);
	}


	/// <summary>
	/// A project the user picked wins. Without one, a game built for a single
	/// platform is built through its only executable project, which leaves the
	/// projects of the other platforms alone.
	/// </summary>
	private static SolutionProject? ResolveMainProject(
		SolutionLayout layout,
		string? mainProjectFilePath,
		Action<string> log
	)
	{
		if (mainProjectFilePath is null) return layout.OnlyExecutableProject;

		var mainProject = layout.FindProject(mainProjectFilePath);

		if (mainProject != null) return mainProject;

		log(
			$"'{mainProjectFilePath}' is not a project of {Path.GetFileName(layout.FilePath)}, " +
			"so the editor builds the projects it can"
		);

		return layout.OnlyExecutableProject;
	}


	private static Result<ISolutionSession> Load(
		SolutionLayout layout,
		SolutionProject? mainProject,
		IReadOnlyList<string> assemblyPaths,
		Action<string> log
	)
	{
		var context = new ProjectAssemblyContext(assemblyPaths);

		try
		{
			var assemblies = LoadProjectAssemblies(context, assemblyPaths, log);

			// The loader would hand the game this editor's Contracts whatever it
			// asks for, so the version is checked here instead.
			if (ContractsCompatibility.FindIncompatibility(assemblies) is { } incompatibility)
			{
				context.Unload();

				return Result.Error(
					"The game needs a different version of NGame.Contracts than this editor has",
					incompatibility
				);
			}


			var assets = new AssetFileIndex(layout.Directory);
			assets.Start();

			return Result.Success<ISolutionSession>(
				new SolutionSession(
					layout,
					mainProject,
					assemblyPaths,
					ProjectTypeScanner.Scan(assemblies),
					assets,
					context,
					CreateJsonOptions(assemblies)
				)
			);
		}
		catch
		{
			context.Unload();
			throw;
		}
	}


	/// <summary>
	/// Walks the reference graph of the built assemblies and keeps the ones that
	/// use NGame, so the projects of a split game and plugin assemblies all
	/// contribute their types.
	/// </summary>
	private static List<Assembly> LoadProjectAssemblies(
		ProjectAssemblyContext context,
		IReadOnlyList<string> assemblyPaths,
		Action<string> log
	)
	{
		var roots = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);
		var projectAssemblyNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		foreach (var assemblyPath in assemblyPaths)
		{
			var assemblyName = AssemblyName.GetAssemblyName(assemblyPath);

			// One context can only hold a name once, and two projects of a game
			// can compile to the same one.
			if (!projectAssemblyNames.Add(assemblyName.Name!))
			{
				log(
					$"Skipped '{Path.GetFileName(assemblyPath)}': " +
					$"another project already produced '{assemblyName.Name}'"
				);

				continue;
			}

			roots[assemblyName.FullName!] = context.LoadFromAssemblyPath(assemblyPath);
		}

		var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var pending = new Queue<AssemblyName>(roots.Keys.Select(x => new AssemblyName(x)));

		var assemblies = new List<Assembly>();

		while (pending.Count > 0)
		{
			var name = pending.Dequeue();
			if (!visited.Add(name.FullName!)) continue;

			if (!roots.TryGetValue(name.FullName!, out var assembly))
			{
				try
				{
					assembly = context.LoadFromAssemblyName(name);
				}
				catch (Exception e) when (e is FileNotFoundException or BadImageFormatException)
				{
					continue;
				}
			}

			var references = assembly.GetReferencedAssemblies();

			foreach (var reference in references)
			{
				pending.Enqueue(reference);
			}

			if (references.Any(x =>
					x.Name is "NGame.Contracts" or "NGame.Engine"))
			{
				assemblies.Add(assembly);
			}
		}

		return assemblies;
	}


	/// <summary>
	/// Builds the value formats from what the loaded assemblies contribute, so
	/// the editor never has to know which converters an engine version ships.
	/// </summary>
	private static JsonSerializerOptions CreateJsonOptions(IEnumerable<Assembly> assemblies)
	{
		var options = new JsonSerializerOptions();

		foreach (var contribution in FindContributions(assemblies))
		{
			foreach (var converter in contribution.Converters)
			{
				options.Converters.Add(converter);
			}

			foreach (var resolver in contribution.Resolvers)
			{
				options.TypeInfoResolverChain.Add(resolver);
			}
		}

		// Last, so a contributed resolver always wins over reflection.
		if (JsonSerializer.IsReflectionEnabledByDefault)
		{
			options.TypeInfoResolverChain.Add(new DefaultJsonTypeInfoResolver());
		}

		return options;
	}


	private static IEnumerable<INGameSerializationContribution> FindContributions(
		IEnumerable<Assembly> assemblies
	) =>
		assemblies
			.SelectMany(ProjectTypeScanner.GetLoadableTypes)
			.Where(type =>
				!type.IsAbstract &&
				!type.IsInterface &&
				typeof(INGameSerializationContribution).IsAssignableFrom(type)
			)
			.Select(type => Activator.CreateInstance(type, nonPublic: true))
			.OfType<INGameSerializationContribution>();
}
