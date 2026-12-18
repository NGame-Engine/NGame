using ReactiveUI;

namespace NGameEditor.App.Widgets.FileBrowsers.Views;



public class FileBrowserViewModel(
	DirectoryOverviewViewModel directoryOverviewViewModel,
	DirectoryContentViewModel directoryContentViewModel
) : ReactiveObject
{
	public DirectoryOverviewViewModel DirectoryOverviewViewModel { get; } = directoryOverviewViewModel;
	public DirectoryContentViewModel DirectoryContentViewModel { get; } = directoryContentViewModel;
}
