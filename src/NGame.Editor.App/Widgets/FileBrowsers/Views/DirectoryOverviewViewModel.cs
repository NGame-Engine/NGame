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
		}
	}

	public ObservableCollectionExtended<DirectoryViewModel> RootDirectories { get; } = [];
	public ObservableCollectionExtended<DirectoryViewModel> SelectedDirectories { get; } = [];
}
