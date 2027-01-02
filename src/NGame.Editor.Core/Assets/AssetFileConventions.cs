using NGame.Assets;

namespace NGame.Editor.Core.Assets;



public static class AssetFileConventions
{
	public const string SidecarSuffix = AssetConventions.SidecarSuffix;


	public static IReadOnlyList<string> IgnoredFolders { get; } =
		["bin", "obj", ".git", ".vs", ".idea", AssetConventions.AssetPackSubFolder];


	public static bool IsIgnoredPath(string rootDirectory, string fullPath)
	{
		var relativePath = Path.GetRelativePath(rootDirectory, fullPath);
		if (relativePath == ".") return false;

		var segments = relativePath.Split(
			[Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar],
			StringSplitOptions.RemoveEmptyEntries
		);
		return segments.Any(segment =>
			IgnoredFolders.Any(folder =>
				string.Equals(folder, segment, StringComparison.OrdinalIgnoreCase)
			)
		);
	}
}
