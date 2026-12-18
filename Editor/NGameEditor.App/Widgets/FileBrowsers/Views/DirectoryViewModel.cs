using DynamicData.Binding;
using NGameEditor.App.Widgets.ContextMenus.Views;
using ReactiveUI;
using Singulink.IO;

namespace NGameEditor.App.Widgets.FileBrowsers.Views;



public class DirectoryViewModel(
	IAbsoluteDirectoryPath absoluteDirectoryPath,
	ContextMenuViewModel contextMenu
) : ReactiveObject
{
	public IAbsoluteDirectoryPath AbsoluteDirectoryPath { get; } = absoluteDirectoryPath;
	public string Name => AbsoluteDirectoryPath.Name;
	public string DisplayName => $"📁 {AbsoluteDirectoryPath.Name}";

	public ObservableCollectionExtended<DirectoryViewModel> Directories { get; } = [];
	public ObservableCollectionExtended<FileViewModel> Files { get; } = [];

	public ContextMenuViewModel ContextMenu { get; } = contextMenu;
}
