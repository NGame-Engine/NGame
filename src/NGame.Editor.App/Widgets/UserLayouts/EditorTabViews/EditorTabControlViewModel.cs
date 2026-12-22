using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using NGame.Editor.App.Widgets;
using NGame.Editor.App.Widgets.UserLayouts.Data;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.UserLayouts.EditorTabViews;



public class EditorTabControlViewModel : DivisionViewContentBase
{
	private readonly IWidgetStore _widgetStore;

	private EditorTabViewModel? _selectedTab;
	private object? _content;


	public EditorTabControlViewModel(IWidgetStore widgetStore)
	{
		_widgetStore = widgetStore;

		Tabs.CollectionChanged += OnTabsChanged;
	}


	public ObservableCollection<EditorTabViewModel> Tabs { get; } = [];


	public IReadOnlyList<WidgetChoice> AvailableWidgets =>
			[.. _widgetStore
						.Widgets
						.Where(entry => Tabs.All(tab => tab.WidgetId != entry.Id))
						.OrderBy(entry => entry.View.DisplayName)
						.Select(entry => new WidgetChoice(entry.Id, entry.View.DisplayName))];


	public bool HasAvailableWidgets => Tabs.Count < _widgetStore.Widgets.Count;


	public EditorTabViewModel? SelectedTab
	{
		get => _selectedTab;
		set
		{
			this.RaiseAndSetIfChanged(ref _selectedTab, value);
			Content = value?.Content;
		}
	}


	public object? Content
	{
		get => _content;
		private set => this.RaiseAndSetIfChanged(ref _content, value);
	}


	public EditorTabViewModel? AddTab(WidgetId widgetId)
	{
		if (!_widgetStore.TryGetWidget(widgetId, out var view)) return null;
		if (Tabs.Any(tab => tab.WidgetId == widgetId)) return null;

		var tab = Attach(new EditorTabViewModel(widgetId, view));
		Tabs.Add(tab);
		SelectedTab = tab;

		return tab;
	}


	public void MoveTabHere(EditorTabViewModel tab, int index)
	{
		if (tab.Section == this)
		{
			MoveWithin(tab, index);
			return;
		}

		if (Tabs.Any(existing => existing.WidgetId == tab.WidgetId)) return;

		tab.Section?.RemoveTab(tab);

		Tabs.Insert(Math.Clamp(index, 0, Tabs.Count), Attach(tab));
		SelectedTab = tab;
	}


	public void SplitWith(EditorTabViewModel tab, DropSide side)
	{
		if (tab.Section == this) return;
		if (Container?.Owner is null) return;

		tab.Section?.RemoveTab(tab);

		if (Container is not { } division || division.Owner is not { } owner) return;

		var size = division.Size;
		var newSection = new EditorTabControlViewModel(_widgetStore);
		newSection.Append(tab);

		var newDivision = new DivisionViewModel(newSection) { Size = size / 2 };
		division.Size = size / 2;

		var list = new DivisionListViewModel(
				side.IsHorizontal()
						? DivisionOrientation.Horizontal
						: DivisionOrientation.Vertical,
				side.IsLeading()
						? [newDivision, division]
						: [division, newDivision]
		);

		owner.Replace(division, new DivisionViewModel(list) { Size = size });
	}


	public void RemoveTab(EditorTabViewModel tab)
	{
		if (!Tabs.Remove(tab)) return;

		tab.Section = null;

		if (SelectedTab == tab) SelectedTab = Tabs.FirstOrDefault();

		if (Tabs.Count == 0) Collapse();
	}


	private void Append(EditorTabViewModel tab)
	{
		Tabs.Add(Attach(tab));
		SelectedTab = tab;
	}


	private EditorTabViewModel Attach(EditorTabViewModel tab)
	{
		tab.Section = this;
		return tab;
	}


	private void MoveWithin(EditorTabViewModel tab, int index)
	{
		var currentIndex = Tabs.IndexOf(tab);
		if (currentIndex < 0) return;

		if (index > currentIndex) index--;
		index = Math.Clamp(index, 0, Tabs.Count - 1);

		if (index == currentIndex) return;

		Tabs.Move(currentIndex, index);
	}


	private void Collapse()
	{
		if (Tabs.Count > 0) return;
		if (Container is not { } division) return;
		if (division.Owner is not { } list) return;

		list.Remove(division);

		while (list.Items.Count == 1 && list.Container is { } container && container.Owner is { } parent)
		{
			var remaining = list.Items[0];
			remaining.Size = container.Size;
			parent.Replace(container, remaining);
			list = parent;
		}
	}


	private void OnTabsChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		this.RaisePropertyChanged(nameof(AvailableWidgets));
		this.RaisePropertyChanged(nameof(HasAvailableWidgets));
	}
}



public record WidgetChoice(WidgetId WidgetId, string DisplayName);



public class EditorTabViewModel(WidgetId widgetId, IEditorView view)
{
	public WidgetId WidgetId { get; } = widgetId;

	public IEditorView View { get; } = view;

	public string Header => View.DisplayName;

	public EditorTabControlViewModel? Section { get; internal set; }

	public object Content => View;
}
