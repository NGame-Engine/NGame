using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryOverviewViewModel : ReactiveObject
{
	private DirectoryViewModel? _rootDirectory;

	public DirectoryViewModel? RootDirectory
	{
		get => _rootDirectory;
		set
		{
			this.RaiseAndSetIfChanged(ref _rootDirectory, value);

			RootDirectories.Clear();
			if (value != null) RootDirectories.Add(value);
		}
	}

	public ObservableCollectionExtended<DirectoryViewModel> RootDirectories { get; } = [];
	public ObservableCollectionExtended<DirectoryViewModel> SelectedDirectories { get; } = [];
}
