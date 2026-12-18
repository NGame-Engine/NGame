using System.Reflection;
using System.Runtime.Loader;

namespace NGame.Editor.Core.Projects;



/// <summary>
/// Loads a game and its dependencies next to the editor. Assemblies the editor
/// already has are shared, so the engine types of both sides are the same types
/// and an asset of the game is an <see cref="NGame.Engine.Asset"/> here.
/// </summary>
internal sealed class ProjectAssemblyContext(IReadOnlyList<string> assemblyPaths)
	: AssemblyLoadContext(
		$"NGame.Editor:{Path.GetDirectoryName(assemblyPaths[0])}",
		isCollectible: true
	)
{
	private readonly AssemblyDependencyResolver[] _resolvers =
		assemblyPaths
			.Select(x => new AssemblyDependencyResolver(x))
			.ToArray();


	protected override Assembly? Load(AssemblyName assemblyName)
	{
		try
		{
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
}
