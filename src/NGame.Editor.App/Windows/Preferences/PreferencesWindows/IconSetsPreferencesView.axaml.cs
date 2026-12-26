using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace NGame.Editor.App.Windows.Preferences.PreferencesWindows;



public partial class IconSetsPreferencesView : UserControl
{
	private const double DragThreshold = 4d;

	private static readonly DataFormat<IconSetItemViewModel> IconSetFormat =
		DataFormat.CreateInProcessFormat<IconSetItemViewModel>("ngame-icon-set");

	private IconSetItemViewModel? _pressedIconSet;
	private PointerPressedEventArgs? _pressedEvent;
	private Point _pressedPosition;


	public IconSetsPreferencesView()
	{
		InitializeComponent();

		AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel);
		AddHandler(PointerMovedEvent, OnPointerMoved, RoutingStrategies.Tunnel);
		AddHandler(PointerReleasedEvent, OnPointerReleased, RoutingStrategies.Tunnel);

		DragDrop.SetAllowDrop(IconSetsList, true);
		DragDrop.AddDragOverHandler(IconSetsList, OnIconSetsDragOver);
		DragDrop.AddDropHandler(IconSetsList, OnIconSetsDrop);
	}


	private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
	{
		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
		if (e.Source is not Visual source) return;

		var iconSet = FindIconSet(source);
		if (iconSet == null) return;

		_pressedIconSet = iconSet;
		_pressedEvent = e;
		_pressedPosition = e.GetPosition(this);
	}


	private void OnPointerMoved(object? sender, PointerEventArgs e)
	{
		if (_pressedIconSet is not { } iconSet ||
			_pressedEvent is not { } pressedEvent) return;

		if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
		{
			ResetPressed();
			return;
		}

		var delta = e.GetPosition(this) - _pressedPosition;
		if (Math.Abs(delta.X) < DragThreshold &&
			Math.Abs(delta.Y) < DragThreshold) return;

		ResetPressed();
		StartDrag(iconSet, pressedEvent);
	}


	private void OnPointerReleased(object? sender, PointerReleasedEventArgs e) =>
		ResetPressed();


	private static async void StartDrag(
		IconSetItemViewModel iconSet,
		PointerPressedEventArgs pressedEvent
	)
	{
		var dataTransfer = new DataTransfer();
		dataTransfer.Add(DataTransferItem.Create(IconSetFormat, iconSet));

		await DragDrop.DoDragDropAsync(pressedEvent, dataTransfer, DragDropEffects.Move);
	}


	private void OnIconSetsDragOver(object? sender, DragEventArgs e)
	{
		if (!TryGetDraggedIconSet(e.DataTransfer, out _)) return;

		e.DragEffects = DragDropEffects.Move;
		e.Handled = true;
	}


	private void OnIconSetsDrop(object? sender, DragEventArgs e)
	{
		if (DataContext is not IconSetsPreferencesViewModel viewModel) return;
		if (!TryGetDraggedIconSet(e.DataTransfer, out var iconSet)) return;

		var fromIndex = viewModel.IconSets.IndexOf(iconSet);
		if (fromIndex < 0) return;

		var insertIndex = GetInsertIndex(e.GetPosition(IconSetsList));
		if (insertIndex > fromIndex) insertIndex--;

		var targetIndex = Math.Clamp(insertIndex, 0, viewModel.IconSets.Count - 1);
		viewModel.MoveIconSet(fromIndex, targetIndex);

		e.DragEffects = DragDropEffects.Move;
		e.Handled = true;
	}


	private int GetInsertIndex(Point position)
	{
		for (var index = 0; index < IconSetsList.ItemCount; index++)
		{
			if (IconSetsList.ContainerFromIndex(index) is not { } container) continue;

			var top = container.TranslatePoint(new Point(0, 0), IconSetsList);
			if (top is { } point &&
				position.Y < point.Y + container.Bounds.Height / 2)
			{
				return index;
			}
		}

		return IconSetsList.ItemCount;
	}


	private static IconSetItemViewModel? FindIconSet(Visual? source)
	{
		for (var visual = source; visual != null; visual = visual.GetVisualParent())
		{
			if (visual is StyledElement
				{
					DataContext: IconSetItemViewModel iconSet
				}) return iconSet;
		}

		return null;
	}


	private static bool TryGetDraggedIconSet(
		IDataTransfer? dataTransfer,
		out IconSetItemViewModel iconSet
	)
	{
		iconSet = null!;

		var dragged = dataTransfer?.TryGetValue(IconSetFormat);
		if (dragged == null) return false;

		iconSet = dragged;
		return true;
	}


	private void ResetPressed()
	{
		_pressedIconSet = null;
		_pressedEvent = null;
	}
}
