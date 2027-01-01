using System.Reactive.Linq;
using DynamicData.Binding;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.InspectorViews;



public class InspectorViewModel : ReactiveObject, IEditorView
{
	public InspectorViewModel()
	{
		_canEditTitle = this.WhenAnyValue(x => x.UpdateTitle)
			.Select(updateTitle => updateTitle != null)
			.ToProperty(this, x => x.CanEditTitle);
	}


	public string DisplayName => "Inspector";

	public string Icon
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "❔";


	public string Title
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";

	public Action<string>? UpdateTitle
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	private readonly ObservableAsPropertyHelper<bool> _canEditTitle;

	public bool CanEditTitle => _canEditTitle.Value;


	public ObservableCollectionExtended<CustomEditorViewModel> CustomEditors { get; } = [];
}
