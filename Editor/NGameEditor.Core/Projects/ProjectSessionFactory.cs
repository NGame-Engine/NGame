using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using NGame.Serialization;
using NGameEditor.Core.Assets;
using NGameEditor.Core.Results;

namespace NGameEditor.Core.Projects;



public interface IProjectSessionFactory
{
	Task<Result<IProjectSession>> Create(
		string projectFilePath,
		Action<string> log,
		CancellationToken ct = default
	);
}



internal sealed class ProjectSessionFactory(IProjectBuilder projectBuilder)
	: IProjectSessionFactory
{
	public async Task<Result<IProjectSession>> Create(
		string projectFilePath,
		Action<string> log,
		CancellationToken ct = default
	)
	{
		var buildResult = await projectBuilder.Build(projectFilePath, log, ct);
		if (!buildResult.TryGetValue(out var assemblyPath))
		{
			return Result.Error(buildResult.Errors);
		}

		return Result.Try(() => Load(projectFilePath, assemblyPath));
	}


	private static IProjectSession Load(string projectFilePath, string assemblyPath)
	{
		var context = new ProjectAssemblyContext(assemblyPath);

		try
		{
			var assemblies = LoadProjectAssemblies(context, assemblyPath);

			var assets = new AssetFileIndex(Path.GetDirectoryName(projectFilePath)!);
			assets.Start();

			return new ProjectSession(
				projectFilePath,
				assemblyPath,
				ProjectTypeScanner.Scan(assemblies),
				assets,
				context,
				CreateJsonOptions(assemblies)
			);
		}
		catch
		{
			context.Unload();
			throw;
		}
	}


	/// <summary>
	/// Walks the reference graph of the project and keeps the assemblies that
	/// use NGame, so plugin assemblies contribute their types too.
	/// </summary>
	private static List<Assembly> LoadProjectAssemblies(
		ProjectAssemblyContext context,
		string assemblyPath
	)
	{
		var mainAssembly = context.LoadFromAssemblyPath(assemblyPath);

		var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var pending = new Queue<AssemblyName>();
		pending.Enqueue(mainAssembly.GetName());

		var assemblies = new List<Assembly>();

		while (pending.Count > 0)
		{
			var name = pending.Dequeue();
			if (!visited.Add(name.FullName!)) continue;

			Assembly assembly;
			try
			{
				assembly = context.LoadFromAssemblyName(name);
			}
			catch (Exception e) when (e is FileNotFoundException or BadImageFormatException)
			{
				continue;
			}

			var references = assembly.GetReferencedAssemblies();

			foreach (var reference in references)
			{
				pending.Enqueue(reference);
			}

			if (references.Any(x =>
					x.Name is "NGame.Contracts" or "NGame.Standard" or "NGame.Engine"))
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
