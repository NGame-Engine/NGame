using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentViewModel : ReactiveObject
{
	private string _directoryName = "";

	public string DirectoryName
	{
		get => _directoryName;
		set => this.RaiseAndSetIfChanged(ref _directoryName, value);
	}

	public ObservableCollectionExtended<DirectoryContentItemViewModel> Items { get; } = [];
	public ObservableCollectionExtended<DirectoryContentItemViewModel> SelectedItems { get; } = [];
}
