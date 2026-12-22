using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public partial class ListEditorView : UserControl
{
	private const double DragThreshold = 4d;

	private static readonly DataFormat<ListEntryViewModel> EntryFormat =
		DataFormat.CreateInProcessFormat<ListEntryViewModel>("ngame-editor-list-entry");

	private ListEntryViewModel? _pressedEntry;
	private PointerPressedEventArgs? _pressedEvent;
	private Point _pressedPosition;


	public ListEditorView()
	{
		InitializeComponent();

		AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel);
		AddHandler(PointerMovedEvent, OnPointerMoved, RoutingStrategies.Tunnel);
		AddHandler(PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Tunnel);

		DragDrop.SetAllowDrop(EntriesControl, true);
		DragDrop.AddDragOverHandler(EntriesControl, OnEntriesDragOver);
		DragDrop.AddDropHandler(EntriesControl, OnEntriesDrop);
	}


	private void OnSizeKeyDown(object? sender, KeyEventArgs e)
	{
		if (e.Key != Key.Enter) return;

		if (DataContext is ListEditorViewModel viewModel) viewModel.ApplySize();

		e.Handled = true;
	}


	private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
	{
		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
		if (e.Source is not Visual source || !IsDragHandleSource(source)) return;

		var entry = FindEntry(source);
		if (entry == null) return;

		_pressedEntry = entry;
		_pressedEvent = e;
		_pressedPosition = e.GetPosition(this);
	}


	private void OnPointerMoved(object? sender, PointerEventArgs e)
	{
		if (_pressedEntry is not { } entry || _pressedEvent is not { } pressedEvent) return;

		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
		{
			ResetPressed();
			return;
		}

		var delta = e.GetPosition(this) - _pressedPosition;
		if (Math.Abs(delta.X) < DragThreshold && Math.Abs(delta.Y) < DragThreshold) return;

		ResetPressed();
		StartDrag(entry, pressedEvent);
	}


	private void OnPointerReleased(object? sender, PointerReleasedEventArgs e) => ResetPressed();


	private async void StartDrag(ListEntryViewModel entry, PointerPressedEventArgs pressedEvent)
	{
		var dataTransfer = new DataTransfer();
		dataTransfer.Add(DataTransferItem.Create(EntryFormat, entry));

		await DragDrop.DoDragDropAsync(pressedEvent, dataTransfer, DragDropEffects.Move);
	}


	private void OnEntriesDragOver(object? sender, DragEventArgs e)
	{
		if (!TryGetDraggedEntry(e.DataTransfer, out _)) return;

		e.DragEffects = DragDropEffects.Move;
		e.Handled = true;
	}


	private void OnEntriesDrop(object? sender, DragEventArgs e)
	{
		if (DataContext is not ListEditorViewModel viewModel) return;
		if (!TryGetDraggedEntry(e.DataTransfer, out var entry)) return;

		var fromIndex = viewModel.Entries.IndexOf(entry);
		if (fromIndex < 0) return;

		var insertIndex = GetInsertIndex(e.GetPosition(EntriesControl));
		if (insertIndex > fromIndex) insertIndex--;

		var targetIndex = Math.Clamp(insertIndex, 0, viewModel.Entries.Count - 1);
		if (targetIndex != fromIndex) viewModel.MoveEntry(fromIndex, targetIndex);

		e.DragEffects = DragDropEffects.Move;
		e.Handled = true;
	}


	private int GetInsertIndex(Point position)
	{
		for (var index = 0; index < EntriesControl.ItemCount; index++)
		{
			if (EntriesControl.ContainerFromIndex(index) is not { } container) continue;

			var top = container.TranslatePoint(new Point(0, 0), EntriesControl);
			if (top is { } point &&
				position.Y < point.Y + container.Bounds.Height / 2)
			{
				return index;
			}
		}

		return EntriesControl.ItemCount;
	}


	private static ListEntryViewModel? FindEntry(Visual? source)
	{
		for (var visual = source; visual != null; visual = visual.GetVisualParent())
		{
			if (visual is StyledElement { DataContext: ListEntryViewModel entry }) return entry;
		}

		return null;
	}


	private static bool IsDragHandleSource(Visual? source)
	{
		for (var visual = source; visual != null; visual = visual.GetVisualParent())
		{
			if (visual is StyledElement { Name: "DragHandle" }) return true;
		}

		return false;
	}


	private static bool TryGetDraggedEntry(
		IDataTransfer? dataTransfer,
		out ListEntryViewModel entry
	)
	{
		entry = null!;

		if (dataTransfer == null) return false;

		var dragged = dataTransfer.TryGetValue(EntryFormat);
		if (dragged == null) return false;

		entry = dragged;
		return true;
	}


	private void ResetPressed()
	{
		_pressedEntry = null;
		_pressedEvent = null;
	}
}
