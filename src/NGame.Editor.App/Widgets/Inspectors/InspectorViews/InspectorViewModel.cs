using System;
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

	private string _icon = "❔";

	public string Icon
	{
		get => _icon;
		set => this.RaiseAndSetIfChanged(ref _icon, value);
	}


	private string _title = "";

	public string Title
	{
		get => _title;
		set => this.RaiseAndSetIfChanged(ref _title, value);
	}

	private Action<string>? _updateTitle;

	public Action<string>? UpdateTitle
	{
		get => _updateTitle;
		set => this.RaiseAndSetIfChanged(ref _updateTitle, value);
	}

	private readonly ObservableAsPropertyHelper<bool> _canEditTitle;

	public bool CanEditTitle => _canEditTitle.Value;


	public ObservableCollectionExtended<CustomEditorViewModel> CustomEditors { get; } = [];
}
