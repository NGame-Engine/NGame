using System.Collections.ObjectModel;
using System.Windows.Input;
using DynamicData.Binding;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Views;



public class HierarchyViewModel : ReactiveObject, IEditorView
{
	private string _searchFilter = "";

	public string DisplayName => "Hierarchy";


	public string SearchFilter
	{
		get => _searchFilter;
		set => this.RaiseAndSetIfChanged(ref _searchFilter, value);
	}

	public ObservableCollectionExtended<EntityNodeViewModel> SearchResults { get; } = [];
	public ObservableCollection<EntityNodeViewModel> SelectedEntities { get; } = [];


	public ICommand? AddEntity { get; set; }
}
