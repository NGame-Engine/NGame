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
	public string? AssetTypeIdentifier { get; } = assetTypeIdentifier;
}
