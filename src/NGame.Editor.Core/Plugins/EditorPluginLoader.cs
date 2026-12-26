using System.Reflection;
using NGame.Editor;
using NGame.Editor.Core.Icons;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Plugins;



internal static class EditorPluginLoader
{
	public const string PluginDirectoryName = "ngame-editor-plugins";


	public static EditorPluginSession Load(
		ProjectAssemblyContext context,
		IReadOnlyList<string> assemblyPaths,
		Action<string> log,
		IServiceProvider? services = null
	)
	{
		var icons =
			services?.GetService(typeof(IEditorIconLibrary)) as IEditorIconLibrary
			?? new EditorIconLibrary();
		var session = new EditorPluginSession(services, icons);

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
			LoadPlugin(pluginPath, context, session, loadedAssemblyNames, log, services);
		}

		return session;
	}


	private static void LoadPlugin(
		string pluginPath,
		ProjectAssemblyContext context,
		EditorPluginSession session,
		HashSet<string> loadedAssemblyNames,
		Action<string> log,
		IServiceProvider? services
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
			ConfigurePlugin(assemblyName, pluginType, session, log, services);
		}
	}


	private static void ConfigurePlugin(
		string assemblyName,
		Type pluginType,
		EditorPluginSession session,
		Action<string> log,
		IServiceProvider? services
	)
	{
		var registry = new StagingRegistry(services);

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

		CommitIcons(
			assemblyName,
			pluginType.Assembly,
			session,
			registry.Icons,
			log
		);

		foreach (var (discriminator, provider) in registry.AssetPreviewProviders)
		{
			session.RegisterAssetPreviewProvider(discriminator, provider);
		}

		foreach (var (extension, provider) in registry.FilePreviewProviders)
		{
			session.RegisterFilePreviewProvider(extension, provider);
		}

		foreach (var (extension, discriminator) in registry.AssetFileExtensions)
		{
			session.RegisterAssetFileExtension(extension, discriminator);
		}
	}


	private static void CommitIcons(
		string assemblyName,
		Assembly pluginAssembly,
		EditorPluginSession session,
		IEnumerable<StagedIcon> icons,
		Action<string> log
	)
	{
		foreach (var icon in icons)
		{
			using var stream = pluginAssembly.GetManifestResourceStream(icon.ResourceName);
			if (stream == null)
			{
				log(
					$"Editor plugin '{assemblyName}': icon resource " +
					$"'{icon.ResourceName}' was not found"
				);
				continue;
			}

			using var memory = new MemoryStream();
			stream.CopyTo(memory);
			session.RegisterIcon(
				icon.Kind,
				icon.Key,
				memory.ToArray(),
				assemblyName
			);
		}
	}


	private static string Format(Version version) =>
		$"{version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";


	private sealed record StagedIcon(
		EditorIconKind Kind,
		string Key,
		string ResourceName
	);


	private sealed class StagingRegistry(IServiceProvider? services)
		: IEditorPluginRegistry
	{
		public Dictionary<Type, Func<TypeEditorContext, object>> Registrations { get; } = [];
		public List<StagedIcon> Icons { get; } = [];
		public List<(string Discriminator, EditorPreviewProvider Provider)> AssetPreviewProviders { get; } = [];
		public List<(string Extension, EditorPreviewProvider Provider)> FilePreviewProviders { get; } = [];
		public List<(string Extension, string Discriminator)> AssetFileExtensions { get; } = [];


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


		public void RegisterAssetIcon(string discriminator, string resourceName) =>
			Icons.Add(new StagedIcon(
				EditorIconKind.Asset,
				discriminator,
				resourceName
			));


		public void RegisterComponentIcon(string discriminator, string resourceName) =>
			Icons.Add(new StagedIcon(
				EditorIconKind.Component,
				discriminator,
				resourceName
			));


		public void RegisterFileIcon(string extension, string resourceName) =>
			Icons.Add(new StagedIcon(
				EditorIconKind.File,
				EditorIconLibrary.NormalizeExtension(extension),
				resourceName
			));


		public void RegisterAssetPreviewProvider(
			string discriminator,
			EditorPreviewProvider provider
		) =>
			AssetPreviewProviders.Add((discriminator, provider));


		public void RegisterFilePreviewProvider(
			string extension,
			EditorPreviewProvider provider
		) =>
			FilePreviewProviders.Add(
				(EditorIconLibrary.NormalizeExtension(extension), provider)
			);


		public void RegisterAssetFileExtension(string extension, string discriminator) =>
			AssetFileExtensions.Add(
				(EditorIconLibrary.NormalizeExtension(extension), discriminator)
			);


		public T? GetService<T>() where T : class =>
			services?.GetService(typeof(T)) as T;
	}
}
