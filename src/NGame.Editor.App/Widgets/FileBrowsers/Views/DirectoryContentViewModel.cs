using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentViewModel : ReactiveObject
{
	public string DirectoryName
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";

	public ObservableCollectionExtended<DirectoryContentItemViewModel> Items { get; } = [];
	public ObservableCollectionExtended<DirectoryContentItemViewModel> SelectedItems { get; } = [];
}
