using NGame.Editor.Core.Assets;
using ReactiveUI;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class FileViewModel(
	IAbsoluteFilePath absoluteFilePath,
	string? assetTypeIdentifier,
	string? contentFilePath = null
) : ReactiveObject
{
	public IAbsoluteFilePath AbsoluteFilePath { get; } = absoluteFilePath;

	public string ContentFilePath { get; } =
		ResolveContentFilePath(absoluteFilePath.PathExport, contentFilePath);

	public string Name => AbsoluteFilePath.Name;

	public string DisplayName =>
		Name.EndsWith(AssetFileConventions.SidecarSuffix, StringComparison.Ordinal)
			? Name[..^AssetFileConventions.SidecarSuffix.Length]
			: Name;

	public string? AssetTypeIdentifier { get; } = assetTypeIdentifier;


	private static string ResolveContentFilePath(string path, string? contentFilePath)
	{
		if (contentFilePath != null) return contentFilePath;

		if (!path.EndsWith(AssetFileConventions.SidecarSuffix, StringComparison.Ordinal))
		{
			return path;
		}

		var dataPath = path[..^AssetFileConventions.SidecarSuffix.Length];
		return File.Exists(dataPath) ? dataPath : path;
	}
}
