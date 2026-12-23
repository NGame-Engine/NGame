using System.Reflection;
using NGame.Serialization;

namespace NGame.Editor.Core.Projects;



internal static class ContractsCompatibility
{
	private const int FirstReleaseMajor = 1;


	private static readonly Assembly ContractsAssembly =
		typeof(INGameSerializationContribution).Assembly;


	private static readonly string ContractsAssemblyName =
		ContractsAssembly.GetName().Name!;


	public static Version EditorVersion => ContractsAssembly.GetName().Version!;


	public static bool IsSupported(Version gameVersion) =>
		IsSupported(gameVersion, EditorVersion);


	public static bool IsSupported(Version gameVersion, Version editorVersion)
	{
		// Semantic versioning makes no promise about a 0.x version, so there is
		// no rule to apply while either side is still in it.
		if (gameVersion.Major < FirstReleaseMajor ||
		    editorVersion.Major < FirstReleaseMajor)
		{
			return true;
		}

		return
			gameVersion.Major == editorVersion.Major &&
			gameVersion.Minor <= editorVersion.Minor;
	}


	public static string? FindIncompatibility(IEnumerable<Assembly> assemblies) =>
		assemblies
			.Select(x => (Assembly: x.GetName().Name, Version: GetRequiredVersion(x)))
			.Where(x => x.Version != null)
			.Where(x => !IsSupported(x.Version!))
			.Select(x =>
				$"'{x.Assembly}' was built against {ContractsAssemblyName} " +
				$"{Format(x.Version!)}, and this editor has {Format(EditorVersion)}."
			)
			.FirstOrDefault();


	public static Version? GetRequiredVersion(Assembly assembly) =>
		assembly
			.GetReferencedAssemblies()
			.FirstOrDefault(x => x.Name == ContractsAssemblyName)
			?.Version;


	private static string Format(Version version) =>
		$"{version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";
}
