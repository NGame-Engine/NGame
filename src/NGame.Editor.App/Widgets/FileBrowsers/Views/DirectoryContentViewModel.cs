using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentViewModel : ReactiveObject
{
	public DirectoryContentViewModel()
	{
		AllDirectories.CollectionChanged += (_, _) => RebuildItems();
		AllFiles.CollectionChanged += (_, _) => RebuildItems();
	}


	public string DirectoryName
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";

	public string SearchFilter
	{
		get;
		set
		{
			if (field == value) return;
			this.RaiseAndSetIfChanged(ref field, value);
			RebuildItems();
		}
	} = "";

	public string? CurrentDirectoryPath
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public bool IsDropTarget
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public ObservableCollectionExtended<DirectoryContentItemViewModel> Items { get; } = [];
	public ObservableCollectionExtended<DirectoryContentItemViewModel> SelectedItems { get; } = [];

	internal ObservableCollectionExtended<DirectoryContentItemViewModel> AllDirectories { get; } = [];
	internal ObservableCollectionExtended<DirectoryContentItemViewModel> AllFiles { get; } = [];


	private void RebuildItems()
	{
		var filter = SearchFilter;
		var desired = new List<DirectoryContentItemViewModel>();

		if (string.IsNullOrWhiteSpace(filter))
		{
			desired.AddRange(AllDirectories);
			desired.AddRange(AllFiles);
		}
		else
		{
			desired.AddRange(AllFiles.Where(file => file.DisplayName.Contains(
				filter,
				StringComparison.OrdinalIgnoreCase
			)));
		}

		for (var index = Items.Count - 1; index >= 0; index--)
		{
			if (!desired.Contains(Items[index])) Items.RemoveAt(index);
		}

		for (var index = 0; index < desired.Count; index++)
		{
			if (index < Items.Count && ReferenceEquals(Items[index], desired[index]))
			{
				continue;
			}

			var existingIndex = Items.IndexOf(desired[index]);
			if (existingIndex >= 0)
			{
				Items.Move(existingIndex, index);
			}
			else
			{
				Items.Insert(index, desired[index]);
			}
		}
	}
}
