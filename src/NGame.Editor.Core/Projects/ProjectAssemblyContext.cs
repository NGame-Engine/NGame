using System.Reflection;
using System.Runtime.Loader;

namespace NGame.Editor.Core.Projects;



internal sealed class ProjectAssemblyContext : AssemblyLoadContext
{
	private readonly AssemblyDependencyResolver[] _resolvers;
	private readonly List<string> _probeDirectories = [];


	public ProjectAssemblyContext(IReadOnlyList<string> assemblyPaths)
		: base(
			$"NGame.Editor:{Path.GetDirectoryName(assemblyPaths[0])}",
			isCollectible: true
		)
	{
		_resolvers =
			assemblyPaths
				.Select(x => new AssemblyDependencyResolver(x))
				.ToArray();

		foreach (var assemblyPath in assemblyPaths)
		{
			foreach (var directory in FindPlatformDependencyDirectories(assemblyPath))
			{
				AddProbeDirectory(directory);
			}
		}
	}


	public void AddProbeDirectory(string directory) =>
		_probeDirectories.Add(directory);


	protected override Assembly? Load(AssemblyName assemblyName)
	{
		try
		{
			// Sharing the editor's copy is what makes the engine types of both
			// sides the same types.
			return Default.LoadFromAssemblyName(assemblyName);
		}
		catch (FileNotFoundException)
		{
			// Not part of the editor, so it can only come from the game.
		}

		foreach (var resolver in _resolvers)
		{
			var path = resolver.ResolveAssemblyToPath(assemblyName);
			if (path == null) continue;

			return LoadFromAssemblyPath(path);
		}

		foreach (var directory in _probeDirectories)
		{
			var candidate = Path.Combine(directory, $"{assemblyName.Name}.dll");
			if (File.Exists(candidate)) return LoadFromAssemblyPath(candidate);
		}

		return null;
	}


	protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
	{
		foreach (var resolver in _resolvers)
		{
			var path = resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
			if (path == null) continue;

			return LoadUnmanagedDllFromPath(path);
		}

		return IntPtr.Zero;
	}


	internal static IEnumerable<string> FindPlatformDependencyDirectories(
		string assemblyPath
	)
	{
		var targetDirectory = Path.GetDirectoryName(
			DotNetProcess.NormalizePath(assemblyPath)
		);
		if (targetDirectory is null) yield break;

		var tfmDirectory = new DirectoryInfo(targetDirectory);
		if (
			!tfmDirectory.Name.StartsWith("net", StringComparison.OrdinalIgnoreCase) ||
			!tfmDirectory.Name.Contains("android", StringComparison.OrdinalIgnoreCase)
		)
		{
			yield break;
		}

		var configurationDirectory = tfmDirectory.Parent;
		var binDirectory = configurationDirectory?.Parent;
		var projectDirectory = binDirectory?.Parent;
		if (configurationDirectory is null || projectDirectory is null) yield break;

		var assetsDirectory = Path.Combine(
			projectDirectory.FullName,
			"obj",
			configurationDirectory.Name,
			tfmDirectory.Name,
			"android",
			"assets"
		);
		if (!Directory.Exists(assetsDirectory)) yield break;

		foreach (
			var abiDirectory in Directory.EnumerateDirectories(assetsDirectory)
				.OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
		)
		{
			yield return abiDirectory;
		}
	}
}
