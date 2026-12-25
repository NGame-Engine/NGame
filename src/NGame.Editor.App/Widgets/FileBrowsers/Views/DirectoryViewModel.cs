using Avalonia.Media.Imaging;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.ContextMenus.Views;
using ReactiveUI;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryViewModel(
	IAbsoluteDirectoryPath absoluteDirectoryPath,
	ContextMenuViewModel contextMenu,
	Bitmap? image = null
) : ReactiveObject
{
	public IAbsoluteDirectoryPath AbsoluteDirectoryPath { get; } = absoluteDirectoryPath;
	public string Name => AbsoluteDirectoryPath.Name;
	public string DisplayName => AbsoluteDirectoryPath.Name;
	public Bitmap? Image { get; } = image;

	public ObservableCollectionExtended<DirectoryViewModel> Directories { get; } = [];
	public ObservableCollectionExtended<FileViewModel> Files { get; } = [];

	public ContextMenuViewModel ContextMenu { get; } = contextMenu;
}
