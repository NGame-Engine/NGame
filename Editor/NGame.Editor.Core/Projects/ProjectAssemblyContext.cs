using System.Reflection;
using System.Runtime.Loader;

namespace NGame.Editor.Core.Projects;



/// <summary>
/// Loads a game project and its dependencies next to the editor. Assemblies the
/// editor already has are shared, so the engine types of both sides are the same
/// types and an asset of the project is an <see cref="NGame.Engine.Asset"/> here.
/// </summary>
internal sealed class ProjectAssemblyContext(string assemblyPath)
	: AssemblyLoadContext($"NGame.Editor:{assemblyPath}", isCollectible: true)
{
	private readonly AssemblyDependencyResolver _resolver = new(assemblyPath);


	protected override Assembly? Load(AssemblyName assemblyName)
	{
		try
		{
			return Default.LoadFromAssemblyName(assemblyName);
		}
		catch (FileNotFoundException)
		{
			// Not part of the editor, so it can only come from the project.
		}

		var path = _resolver.ResolveAssemblyToPath(assemblyName);
		return path == null ? null : LoadFromAssemblyPath(path);
	}


	protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
	{
		var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
		return path == null ? IntPtr.Zero : LoadUnmanagedDllFromPath(path);
	}
}
