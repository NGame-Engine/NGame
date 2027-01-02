using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using ErrorOr;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Palettes;
using NGame.Editor.Core.Plugins;
using NGame.Serialization;

namespace NGame.Editor.Core.Projects;



public interface ISolutionSessionFactory
{
	Task<ErrorOr<ISolutionSession>> Create(
		string solutionFilePath,
		string? mainProjectFilePath,
		Action<string> log,
		CancellationToken ct = default
	);
}



internal sealed class SolutionSessionFactory(
	ISolutionLayoutReader layoutReader,
	ISolutionBuilder solutionBuilder,
	IServiceProvider services,
	IEditorHistory history,
	IEditorMutations mutations
) : ISolutionSessionFactory
{
	public async Task<ErrorOr<ISolutionSession>> Create(
		string solutionFilePath,
		string? mainProjectFilePath,
		Action<string> log,
		CancellationToken ct = default
	)
	{
		var layoutResult = await layoutReader.Read(solutionFilePath, log, ct);
		if (layoutResult.IsError) return layoutResult.Errors;

		var layout = layoutResult.Value;

		var mainProject = ResolveMainProject(layout, mainProjectFilePath, log);

		var projectsToBuild = mainProject is null
			? layout.Projects.Select(x => x.FilePath).ToList()
			: [mainProject.FilePath];

		var buildResult = await solutionBuilder.Build(projectsToBuild, log, ct);
		if (buildResult.IsError) return buildResult.Errors;

		var assemblyPaths = buildResult.Value;

		return Load(layout, mainProject, assemblyPaths, log, services, history, mutations);
	}


	// Building a project builds what it references, so one platform head is
	// enough and the heads of the other platforms stay untouched. Only projects
	// listed in the solution are candidates; folders inside the solution
	// directory are not scanned.
	internal static SolutionProject? ResolveMainProject(
		SolutionLayout layout,
		string? mainProjectFilePath,
		Action<string> log
	)
	{
		if (mainProjectFilePath is not null)
		{
			var mainProject = layout.FindProject(mainProjectFilePath);

			if (mainProject is { ProducesExecutable: true }) return mainProject;

			log(
				mainProject is null
					? $"'{mainProjectFilePath}' is not a project of {Path.GetFileName(layout.FilePath)}"
					: $"'{mainProjectFilePath}' does not produce an executable"
			);
		}

		return layout.FirstExecutableProject;
	}


	private static ErrorOr<ISolutionSession> Load(
		SolutionLayout layout,
		SolutionProject? mainProject,
		IReadOnlyList<string> assemblyPaths,
		Action<string> log,
		IServiceProvider services,
		IEditorHistory history,
		IEditorMutations mutations
	)
	{
		var context = new ProjectAssemblyContext(assemblyPaths);

		try
		{
			var assemblies = LoadProjectAssemblies(context, assemblyPaths, log);

			// The loader would hand the game this editor's Contracts whatever it
			// asks for, so the version is checked here instead.
			if (ContractsCompatibility.FindIncompatibility(assemblies) is
				{ } incompatibility)
			{
				context.Unload();

				return Error.Failure(
					"The game needs a different version of NGame.Contracts than this editor has",
					incompatibility
				);
			}


			var assets = new AssetFileIndex(layout.Directory);
			assets.Start();

			var types = ProjectTypeScanner.Scan(assemblies);
			var jsonOptions = CreateJsonOptions(assemblies);
			var palettes = new PaletteIndex(assets, types, jsonOptions);
			var plugins = EditorPluginLoader.Load(
				context,
				assemblyPaths,
				log,
				services
			);

			return new SolutionSession(
				layout,
				mainProject,
				assemblyPaths,
				types,
				assets,
				palettes,
				context,
				jsonOptions,
				plugins,
				history,
				mutations
			);
		}
		catch
		{
			context.Unload();
			throw;
		}
	}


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

			roots[assemblyName.FullName] = context.LoadFromAssemblyPath(assemblyPath);
		}

		var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var pending =
			new Queue<AssemblyName>(roots.Keys.Select(x => new AssemblyName(x)));

		var assemblies = new List<Assembly>();

		while (pending.Count > 0)
		{
			var name = pending.Dequeue();
			if (!visited.Add(name.FullName)) continue;

			if (!roots.TryGetValue(name.FullName, out var assembly))
			{
				try
				{
					assembly = context.LoadFromAssemblyName(name);
				}
				catch (Exception e) when (e is FileNotFoundException
											  or BadImageFormatException)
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


	private static JsonSerializerOptions CreateJsonOptions(
		IEnumerable<Assembly> assemblies
	)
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
