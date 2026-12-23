using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using NGame.Editor;

namespace NGame.Editor.Core.Plugins;



internal static class EditorApiCompatibility
{
	private const int FirstReleaseMajor = 1;

	private static readonly string ApiAssemblyName =
		typeof(IEditorPlugin).Assembly.GetName().Name!;


	public static Version EditorVersion =>
		typeof(IEditorPlugin).Assembly.GetName().Version!;


	public static bool IsSupported(Version pluginVersion) =>
		IsSupported(pluginVersion, EditorVersion);


	public static bool IsSupported(Version pluginVersion, Version editorVersion)
	{
		if (pluginVersion.Major < FirstReleaseMajor || editorVersion.Major < FirstReleaseMajor)
		{
			return true;
		}

		return
			pluginVersion.Major == editorVersion.Major &&
			pluginVersion.Minor <= editorVersion.Minor;
	}


	public static Version? ReadRequiredVersion(string assemblyPath)
	{
		using var stream = File.OpenRead(assemblyPath);
		using var executable = new PEReader(stream);
		var reader = executable.GetMetadataReader();

		foreach (var handle in reader.AssemblyReferences)
		{
			var reference = reader.GetAssemblyReference(handle);
			if (reader.GetString(reference.Name) != ApiAssemblyName) continue;

			return reference.Version;
		}

		return null;
	}
}
