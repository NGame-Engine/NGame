using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class FileBrowserViewModel : ReactiveObject, IEditorView
{
	public FileBrowserViewModel(
		DirectoryOverviewViewModel directoryOverviewViewModel,
		DirectoryContentViewModel directoryContentViewModel
	)
	{
		DirectoryOverviewViewModel = directoryOverviewViewModel;
		DirectoryContentViewModel = directoryContentViewModel;
		SetBigIconsView = ReactiveCommand.Create(
			() => SetViewMode(FileBrowserViewMode.BigIcons)
		);
		SetListView = ReactiveCommand.Create(
			() => SetViewMode(FileBrowserViewMode.List)
		);
	}


	public string DisplayName => "Files";

	public DirectoryOverviewViewModel DirectoryOverviewViewModel { get; }
	public DirectoryContentViewModel DirectoryContentViewModel { get; }

	public string SearchFilter
	{
		get;
		set
		{
			if (field == value) return;
			this.RaiseAndSetIfChanged(ref field, value);
			DirectoryOverviewViewModel.SearchFilter = value;
		}
	} = "";

	public FileBrowserViewMode ViewMode
	{
		get;
		set
		{
			if (field == value) return;
			this.RaiseAndSetIfChanged(ref field, value);
			this.RaisePropertyChanged(nameof(IsBigIconsView));
			this.RaisePropertyChanged(nameof(IsListView));
		}
	} = FileBrowserViewMode.BigIcons;

	public bool IsBigIconsView => ViewMode == FileBrowserViewMode.BigIcons;
	public bool IsListView => ViewMode == FileBrowserViewMode.List;

	public ICommand SetBigIconsView { get; }
	public ICommand SetListView { get; }


	private void SetViewMode(FileBrowserViewMode mode)
	{
		ViewMode = mode;
		this.RaisePropertyChanged(nameof(IsBigIconsView));
		this.RaisePropertyChanged(nameof(IsListView));
	}
}
