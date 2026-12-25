using NGame.Editor.Core.Assets;
using ReactiveUI;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class FileViewModel(
	IAbsoluteFilePath absoluteFilePath,
	string? assetTypeIdentifier
) : ReactiveObject
{
	public IAbsoluteFilePath AbsoluteFilePath { get; } = absoluteFilePath;
	public string Name => AbsoluteFilePath.Name;

	public string DisplayName =>
		Name.EndsWith(AssetFileConventions.SidecarSuffix, StringComparison.Ordinal)
			? Name[..^AssetFileConventions.SidecarSuffix.Length]
			: Name;

	public string? AssetTypeIdentifier { get; } = assetTypeIdentifier;
}
