using System.Collections.ObjectModel;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using NGame.Editor.App.Widgets.UserLayouts.Data;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.UserLayouts.EditorTabViews;



public class EditorTabControlViewModel : DivisionViewContentBase
{
	private EditorTabViewModel? _selectedTab;
	private object? _content;


	public static IBrush Background { get; } =
		new ImmutableSolidColorBrush(Color.Parse("#ff222222"));

	public ObservableCollection<EditorTabViewModel> Tabs { get; set; } = [];

	public EditorTabViewModel? SelectedTab
	{
		get => _selectedTab;
		set
		{
			this.RaiseAndSetIfChanged(ref _selectedTab, value);
			Content = _selectedTab?.Content;
		}
	}

	public object? Content
	{
		get => _content;
		set => this.RaiseAndSetIfChanged(ref _content, value);
	}
}



public class EditorTabViewModel(WidgetId widgetId, string header, object content) : ReactiveObject
{
	private string _header = header;
	private object _content = content;

	public WidgetId WidgetId { get; } = widgetId;

	public string Header
	{
		get => _header;
		set => this.RaiseAndSetIfChanged(ref _header, value);
	}

	public object Content
	{
		get => _content;
		set => this.RaiseAndSetIfChanged(ref _content, value);
	}
}
