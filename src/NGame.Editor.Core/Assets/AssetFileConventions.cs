using NGame.Assets;

namespace NGame.Editor.Core.Assets;



public static class AssetFileConventions
{
	public const string SidecarSuffix = AssetConventions.SidecarSuffix;


	public static IReadOnlyList<string> IgnoredFolders { get; } =
		["bin", "obj", ".git", ".vs", ".idea", AssetConventions.AssetPackSubFolder];
}
