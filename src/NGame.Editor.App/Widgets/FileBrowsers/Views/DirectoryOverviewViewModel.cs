using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryOverviewViewModel : ReactiveObject
{
	public DirectoryViewModel? RootDirectory
	{
		get;
		set
		{
			this.RaiseAndSetIfChanged(ref field, value);

			RootDirectories.Clear();
			if (value != null) RootDirectories.Add(value);

			RefreshFilter();
		}
	}

	public string SearchFilter
	{
		get;
		set
		{
			if (field == value) return;
			this.RaiseAndSetIfChanged(ref field, value);
			RefreshFilter();
		}
	} = "";

	public ObservableCollectionExtended<DirectoryViewModel> RootDirectories { get; } = [];
	public ObservableCollectionExtended<DirectoryViewModel> VisibleRootDirectories { get; } = [];
	public ObservableCollectionExtended<DirectoryViewModel> SelectedDirectories { get; } = [];


	public void RefreshFilter()
	{
		var filter = SearchFilter;
		VisibleRootDirectories.Clear();

		foreach (var root in RootDirectories)
		{
			if (root.ApplyFilter(filter)) VisibleRootDirectories.Add(root);
		}
	}
}
