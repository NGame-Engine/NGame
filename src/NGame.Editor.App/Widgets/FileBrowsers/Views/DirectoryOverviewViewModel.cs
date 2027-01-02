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
		var desired = new List<DirectoryViewModel>();

		foreach (var root in RootDirectories)
		{
			if (root.ApplyFilter(filter)) desired.Add(root);
		}

		// Keep existing root instances in place so TreeView selection survives
		// file system updates.
		for (var index = VisibleRootDirectories.Count - 1; index >= 0; index--)
		{
			if (!desired.Contains(VisibleRootDirectories[index]))
			{
				VisibleRootDirectories.RemoveAt(index);
			}
		}

		for (var index = 0; index < desired.Count; index++)
		{
			if (
				index < VisibleRootDirectories.Count &&
				ReferenceEquals(VisibleRootDirectories[index], desired[index])
			)
			{
				continue;
			}

			var existingIndex = VisibleRootDirectories.IndexOf(desired[index]);
			if (existingIndex >= 0)
			{
				VisibleRootDirectories.Move(existingIndex, index);
			}
			else
			{
				VisibleRootDirectories.Insert(index, desired[index]);
			}
		}
	}
}
