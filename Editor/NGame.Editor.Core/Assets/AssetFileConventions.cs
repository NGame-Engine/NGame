using NGame.Assets;

namespace NGame.Editor.Core.Assets;



public static class AssetFileConventions
{
	/// <summary>
	/// Suffix of the JSON sidecar that describes an asset.
	/// </summary>
	public const string SidecarSuffix = AssetConventions.SidecarSuffix;


	/// <summary>
	/// Folders that hold build output instead of project sources.
	/// </summary>
	public static IReadOnlyList<string> IgnoredFolders { get; } =
		["bin", "obj", ".git", ".vs", ".idea", AssetConventions.AssetPackSubFolder];
}
