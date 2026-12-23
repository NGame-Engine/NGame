using System.Reflection;
using NGame.Editor;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Plugins;



internal static class EditorPluginLoader
{
	public const string PluginDirectoryName = "ngame-editor-plugins";


	public static EditorPluginSession Load(
		ProjectAssemblyContext context,
		IReadOnlyList<string> assemblyPaths,
		Action<string> log
	)
	{
		var session = new EditorPluginSession();

		var pluginDirectories = assemblyPaths
			.Select(Path.GetDirectoryName)
			.Where(x => x != null)
			.Select(x => Path.Combine(x!, PluginDirectoryName))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.Where(Directory.Exists)
			.ToList();

		foreach (var directory in pluginDirectories)
		{
			context.AddProbeDirectory(directory);
		}

		var pluginPaths = pluginDirectories
			.SelectMany(directory => Directory.EnumerateFiles(directory, "*.dll"))
			.OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
			.ToList();

		var loadedAssemblyNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		foreach (var pluginPath in pluginPaths)
		{
			LoadPlugin(pluginPath, context, session, loadedAssemblyNames, log);
		}

		return session;
	}


	private static void LoadPlugin(
		string pluginPath,
		ProjectAssemblyContext context,
		EditorPluginSession session,
		HashSet<string> loadedAssemblyNames,
		Action<string> log
	)
	{
		var fileName = Path.GetFileName(pluginPath);

		string assemblyName;
		try
		{
			assemblyName = AssemblyName.GetAssemblyName(pluginPath).Name!;
		}
		catch (Exception e) when (e is BadImageFormatException or IOException)
		{
			log($"Skipped editor plugin '{fileName}': {e.Message}");
			return;
		}

		if (!loadedAssemblyNames.Add(assemblyName)) return;

		Version? requiredVersion;
		try
		{
			requiredVersion = EditorApiCompatibility.ReadRequiredVersion(pluginPath);
		}
		catch (Exception e) when (e is BadImageFormatException or IOException)
		{
			log($"Skipped editor plugin '{fileName}': {e.Message}");
			return;
		}

		if (requiredVersion == null) return;

		if (!EditorApiCompatibility.IsSupported(requiredVersion))
		{
			log(
				$"Skipped editor plugin '{assemblyName}': it was built against " +
				$"NGame.Editor {Format(requiredVersion)}, and this editor has " +
				$"{Format(EditorApiCompatibility.EditorVersion)}"
			);
			return;
		}

		Assembly assembly;
		try
		{
			assembly = context.LoadFromAssemblyPath(pluginPath);
		}
		catch (Exception e) when (e is BadImageFormatException or IOException)
		{
			log($"Unable to load editor plugin '{assemblyName}': {e.Message}");
			return;
		}

		var pluginTypes = ProjectTypeScanner
			.GetLoadableTypes(assembly)
			.Where(type =>
				!type.IsAbstract &&
				typeof(IEditorPlugin).IsAssignableFrom(type)
			)
			.ToList();

		foreach (var pluginType in pluginTypes)
		{
			ConfigurePlugin(assemblyName, pluginType, session, log);
		}
	}


	private static void ConfigurePlugin(
		string assemblyName,
		Type pluginType,
		EditorPluginSession session,
		Action<string> log
	)
	{
		var registry = new StagingRegistry();

		try
		{
			if (Activator.CreateInstance(pluginType) is not IEditorPlugin plugin)
			{
				log($"Unable to create editor plugin '{pluginType.FullName}'");
				return;
			}

			plugin.Configure(registry);
		}
		catch (Exception e)
		{
			log(
				$"Editor plugin '{assemblyName}' failed: {e.GetType().Name}: {e.Message}"
			);
			return;
		}

		foreach (var registration in registry.Registrations)
		{
			try
			{
				session.RegisterTypeEditor(registration.Key, registration.Value);
			}
			catch (InvalidOperationException e)
			{
				log(e.Message);
			}
		}
	}


	private static string Format(Version version) =>
		$"{version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";


	private sealed class StagingRegistry : IEditorPluginRegistry
	{
		public Dictionary<Type, Func<TypeEditorContext, object>> Registrations { get; } = [];


		public void RegisterTypeEditor(
			Type type,
			Func<TypeEditorContext, object> createView
		)
		{
			if (!Registrations.TryAdd(type, createView))
			{
				throw new InvalidOperationException(
					$"The editor plugin registers '{type.FullName}' more than once"
				);
			}
		}
	}
}
