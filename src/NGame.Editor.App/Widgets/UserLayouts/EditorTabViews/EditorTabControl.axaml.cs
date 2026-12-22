using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;

namespace NGame.Editor.App.Widgets.UserLayouts.EditorTabViews;



public partial class EditorTabControl : UserControl
{
	private const double DragThreshold = 4d;

	private static readonly DataFormat<EditorTabViewModel> TabFormat =
			DataFormat.CreateInProcessFormat<EditorTabViewModel>("ngame-editor-tab");

	private PointerPressedEventArgs? _pressedEvent;
	private EditorTabViewModel? _pressedTab;
	private Point _pressedPosition;


	public EditorTabControl()
	{
		InitializeComponent();

		AddTabButton.Click += OnAddTabButtonClicked;

		AddHandler(PointerPressedEvent, OnTabPointerPressed, RoutingStrategies.Tunnel);
		AddHandler(PointerMovedEvent, OnTabPointerMoved, RoutingStrategies.Tunnel);
		AddHandler(PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Tunnel);

		DragDrop.SetAllowDrop(TabStrip, true);
		DragDrop.AddDragOverHandler(TabStrip, OnTabStripDragOver);
		DragDrop.AddDropHandler(TabStrip, OnTabStripDrop);

		DragDrop.SetAllowDrop(TabBar, true);
		DragDrop.AddDragOverHandler(TabBar, OnTabStripDragOver);
		DragDrop.AddDropHandler(TabBar, OnTabStripDrop);

		DragDrop.SetAllowDrop(ContentBorder, true);
		DragDrop.AddDragOverHandler(ContentBorder, OnContentDragOver);
		DragDrop.AddDragLeaveHandler(ContentBorder, OnContentDragLeave);
		DragDrop.AddDropHandler(ContentBorder, OnContentDrop);
	}


	private void OnAddTabButtonClicked(object? sender, RoutedEventArgs e)
	{
		if (DataContext is not EditorTabControlViewModel viewModel) return;

		var flyout = new MenuFlyout();
		foreach (var choice in viewModel.AvailableWidgets)
		{
			var menuItem = new MenuItem { Header = choice.DisplayName };
			menuItem.Click += (_, _) => viewModel.AddTab(choice.WidgetId);
			flyout.Items.Add(menuItem);
		}

		flyout.ShowAt(AddTabButton);
	}


	private void OnTabPointerPressed(object? sender, PointerPressedEventArgs e)
	{
		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;

		var tab = FindTab(e.Source as Visual);
		if (tab == null) return;

		_pressedTab = tab;
		_pressedEvent = e;
		_pressedPosition = e.GetPosition(this);
	}


	private void OnTabPointerMoved(object? sender, PointerEventArgs e)
	{
		if (_pressedTab is not { } tab || _pressedEvent is not { } pressedEvent) return;

		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
		{
			ResetPressed();
			return;
		}

		var delta = e.GetPosition(this) - _pressedPosition;
		if (Math.Abs(delta.X) < DragThreshold && Math.Abs(delta.Y) < DragThreshold) return;

		ResetPressed();
		StartTabDrag(tab, pressedEvent);
	}


	private void OnPointerReleased(object? sender, PointerReleasedEventArgs e) =>
			ResetPressed();


	private async void StartTabDrag(EditorTabViewModel tab, PointerPressedEventArgs pressedEvent)
	{
		var dataTransfer = new DataTransfer();
		dataTransfer.Add(DataTransferItem.Create(TabFormat, tab));

		await DragDrop.DoDragDropAsync(pressedEvent, dataTransfer, DragDropEffects.Move);
	}


	private void OnTabStripDragOver(object? sender, DragEventArgs e)
	{
		if (DataContext is not EditorTabControlViewModel viewModel) return;
		if (!TryGetDraggedTab(e.DataTransfer, out var tab)) return;

		e.DragEffects =
				CanDropIntoTabStrip(viewModel, tab)
						? DragDropEffects.Move
						: DragDropEffects.None;

		e.Handled = true;
	}


	private void OnTabStripDrop(object? sender, DragEventArgs e)
	{
		if (DataContext is not EditorTabControlViewModel viewModel) return;
		if (!TryGetDraggedTab(e.DataTransfer, out var tab)) return;
		if (!CanDropIntoTabStrip(viewModel, tab)) return;

		var index = GetInsertIndex(e.GetPosition(TabStrip));
		viewModel.MoveTabHere(tab, index);

		e.DragEffects = DragDropEffects.Move;
		e.Handled = true;
	}


	private void OnContentDragOver(object? sender, DragEventArgs e)
	{
		if (DataContext is not EditorTabControlViewModel viewModel) return;

		if (!TryGetDraggedTab(e.DataTransfer, out var tab) || tab.Section == viewModel)
		{
			HideDropHint();
			return;
		}

		ShowDropHint(GetDropSide(e.GetPosition(ContentBorder), ContentBorder.Bounds.Size));

		e.DragEffects = DragDropEffects.Move;
		e.Handled = true;
	}


	private void OnContentDragLeave(object? sender, DragEventArgs e) =>
			HideDropHint();


	private void OnContentDrop(object? sender, DragEventArgs e)
	{
		HideDropHint();

		if (DataContext is not EditorTabControlViewModel viewModel) return;
		if (!TryGetDraggedTab(e.DataTransfer, out var tab)) return;
		if (tab.Section == viewModel) return;

		var side = GetDropSide(e.GetPosition(ContentBorder), ContentBorder.Bounds.Size);
		viewModel.SplitWith(tab, side);

		e.DragEffects = DragDropEffects.Move;
		e.Handled = true;
	}


	private void ShowDropHint(DropSide side)
	{
		var size = ContentBorder.Bounds.Size;

		DropHint.Width = double.NaN;
		DropHint.Height = double.NaN;

		DropHint.HorizontalAlignment = side switch
		{
			DropSide.Left => HorizontalAlignment.Left,
			DropSide.Right => HorizontalAlignment.Right,
			_ => HorizontalAlignment.Stretch
		};

		DropHint.VerticalAlignment = side switch
		{
			DropSide.Top => VerticalAlignment.Top,
			DropSide.Bottom => VerticalAlignment.Bottom,
			_ => VerticalAlignment.Stretch
		};

		if (side.IsHorizontal()) DropHint.Width = size.Width / 2;
		else DropHint.Height = size.Height / 2;

		DropHint.IsVisible = true;
	}


	private void HideDropHint() => DropHint.IsVisible = false;


	private static bool CanDropIntoTabStrip(EditorTabControlViewModel viewModel, EditorTabViewModel tab) =>
			tab.Section == viewModel ||
			viewModel.Tabs.All(existing => existing.WidgetId != tab.WidgetId);


	private int GetInsertIndex(Point position)
	{
		for (var index = 0; index < TabStrip.ItemCount; index++)
		{
			if (TabStrip.ContainerFromIndex(index) is not { } container) continue;

			var center = container.TranslatePoint(
					new Point(container.Bounds.Width / 2, 0),
					TabStrip
			);

			if (center is { } point && position.X < point.X) return index;
		}

		return TabStrip.ItemCount;
	}


	private static EditorTabViewModel? FindTab(Visual? source)
	{
		for (var visual = source; visual != null; visual = visual.GetVisualParent())
		{
			if (visual is StyledElement { DataContext: EditorTabViewModel tab }) return tab;
		}

		return null;
	}


	private static bool TryGetDraggedTab(
			IDataTransfer? dataTransfer,
			out EditorTabViewModel tab
	)
	{
		tab = null!;

		if (dataTransfer == null) return false;

		var dragged = dataTransfer.TryGetValue(TabFormat);
		if (dragged == null) return false;

		tab = dragged;
		return true;
	}


	private void ResetPressed()
	{
		_pressedTab = null;
		_pressedEvent = null;
	}


	private static DropSide GetDropSide(Point position, Size size)
	{
		var left = position.X;
		var right = size.Width - position.X;
		var top = position.Y;
		var bottom = size.Height - position.Y;

		var horizontalDistance = Math.Min(left, right);
		var verticalDistance = Math.Min(top, bottom);

		if (horizontalDistance <= verticalDistance)
		{
			return left <= right ? DropSide.Left : DropSide.Right;
		}

		return top <= bottom ? DropSide.Top : DropSide.Bottom;
	}
}
