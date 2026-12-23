using System.Collections.ObjectModel;
using System.Windows.Input;
using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Views;



public class HierarchyViewModel : ReactiveObject, IEditorView
{
	public string DisplayName => "Hierarchy";


	public string SearchFilter
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";

	public ObservableCollectionExtended<EntityNodeViewModel> SearchResults { get; } = [];
	public ObservableCollection<EntityNodeViewModel> SelectedEntities { get; } = [];


	public ICommand? AddEntity { get; set; }
}
