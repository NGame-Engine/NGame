using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;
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
			var types = ProjectTypeScanner.Scan(assemblies);

			var outputDirectory = Path.GetDirectoryName(assemblyPath)!;
			var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
			{
				ContentRootPath = outputDirectory
			});
			builder.AddNGame();

			var host = builder.Build();
			var jsonOptions = host.Services
				.GetRequiredService<INGameJsonSerializerOptions>()
				.AssetOptions;

			var assets = new AssetFileIndex(Path.GetDirectoryName(projectFilePath)!);
			assets.Start();

			return new ProjectSession(
				projectFilePath,
				assemblyPath,
				types,
				assets,
				host,
				context,
				jsonOptions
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

		var assemblies = new List<Assembly> { typeof(Asset).Assembly };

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

			if (references.Any(x => x.Name is "NGame.Standard" or "NGame.Engine"))
			{
				assemblies.Add(assembly);
			}
		}

		return assemblies;
	}
}
