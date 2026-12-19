using System.Reflection;
using NGame.Serialization;

namespace NGame.Editor.Core.Projects;



/// <summary>
/// Decides whether the editor can work with a game that was compiled against a
/// given version of NGame.Contracts.
/// </summary>
/// <remarks>
/// Contracts follows semantic versioning, so the major version is the promise
/// that the API is unchanged and a game only needs the minor version it was
/// written against. A game on a newer major version uses an API this editor does
/// not have, and a game on an older major version was written for an API that
/// this editor's major version replaced. Inside one major version, a game on a
/// newer minor version uses members that were added after this editor was built.
/// A patch version changes no API at all, so it never decides compatibility.
/// Before 1.0 no rule applies, because semantic versioning promises nothing
/// there.
/// </remarks>
internal static class ContractsCompatibility
{
	private const int FirstReleaseMajor = 1;


	private static readonly Assembly ContractsAssembly =
		typeof(INGameSerializationContribution).Assembly;


	private static readonly string ContractsAssemblyName =
		ContractsAssembly.GetName().Name!;


	/// <summary>
	/// The version of NGame.Contracts this editor was built against.
	/// </summary>
	public static Version EditorVersion => ContractsAssembly.GetName().Version!;


	public static bool IsSupported(Version gameVersion) =>
		IsSupported(gameVersion, EditorVersion);


	public static bool IsSupported(Version gameVersion, Version editorVersion)
	{
		// Semantic versioning makes no promise about a 0.x version, so there is
		// no rule to apply while either side is still in it.
		if (gameVersion.Major < FirstReleaseMajor || editorVersion.Major < FirstReleaseMajor)
		{
			return true;
		}

		return
			gameVersion.Major == editorVersion.Major &&
			gameVersion.Minor <= editorVersion.Minor;
	}


	/// <summary>
	/// Describes a game assembly that asks for a Contracts version this editor
	/// cannot serve, or returns <c>null</c> when every assembly is covered.
	/// </summary>
	public static string? FindIncompatibility(IEnumerable<Assembly> assemblies)
	{
		foreach (var assembly in assemblies)
		{
			var gameVersion = GetRequiredVersion(assembly);

			if (gameVersion == null || IsSupported(gameVersion)) continue;

			return
				$"'{assembly.GetName().Name}' was built against {ContractsAssemblyName} " +
				$"{Format(gameVersion)}, and this editor has {Format(EditorVersion)}.";
		}

		return null;
	}


	public static Version? GetRequiredVersion(Assembly assembly) =>
		assembly
			.GetReferencedAssemblies()
			.FirstOrDefault(x => x.Name == ContractsAssemblyName)
			?.Version;


	private static string Format(Version version) =>
		$"{version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";
}
