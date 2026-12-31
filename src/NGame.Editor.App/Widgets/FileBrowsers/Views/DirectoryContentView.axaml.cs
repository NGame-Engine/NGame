using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public partial class DirectoryContentView : UserControl
{
	private static readonly Cursor DragMoveCursor =
		new(StandardCursorType.DragMove);

	private static readonly Cursor DragCopyCursor =
		new(StandardCursorType.DragCopy);

	private readonly IFileBrowserDropService _dropService;

	private DirectoryContentItemViewModel? _highlightedFolder;
	private bool _isViewHighlighted;


	public DirectoryContentView() : this(
		new FileBrowserDropService(NullLogger<FileBrowserDropService>.Instance)
	)
	{
	}


	public DirectoryContentView(IFileBrowserDropService dropService)
	{
		_dropService = dropService;
		InitializeComponent();

		DragDrop.SetAllowDrop(this, true);
		DragDrop.AddDragEnterHandler(this, OnDragOver);
		DragDrop.AddDragOverHandler(this, OnDragOver);
		DragDrop.AddDragLeaveHandler(this, OnDragLeave);
		DragDrop.AddDropHandler(this, OnDrop);
	}


	private void OnDragOver(object? sender, DragEventArgs e)
	{
		var viewModel = DataContext as DirectoryContentViewModel;

		if (viewModel == null ||
			FileDropHelper.GetDroppedFiles(e.DataTransfer).Count == 0)
		{
			ClearHighlight(viewModel);
			e.DragEffects = DragDropEffects.None;
			e.Handled = true;
			return;
		}

		var folder = FindFolderAt(e.GetPosition(this));
		var destination = folder?.FullPath ?? viewModel.CurrentDirectoryPath;

		if (destination == null)
		{
			ClearHighlight(viewModel);
			e.DragEffects = DragDropEffects.None;
			e.Handled = true;
			return;
		}

		SetHighlight(viewModel, folder);
		e.DragEffects = FileDropHelper.GetEffect(e);
		Cursor = FileDropHelper.IsMove(e) ? DragMoveCursor : DragCopyCursor;
		e.Handled = true;
	}


	private void OnDragLeave(object? sender, DragEventArgs e)
	{
		ClearHighlight(DataContext as DirectoryContentViewModel);
		e.Handled = true;
	}


	private async void OnDrop(object? sender, DragEventArgs e)
	{
		var viewModel = DataContext as DirectoryContentViewModel;
		var files = FileDropHelper.GetDroppedFiles(e.DataTransfer);
		var folder = FindFolderAt(e.GetPosition(this));
		var destination = folder?.FullPath ?? viewModel?.CurrentDirectoryPath;
		var move = FileDropHelper.IsMove(e);

		ClearHighlight(viewModel);

		if (files.Count == 0 || destination == null)
		{
			e.DragEffects = DragDropEffects.None;
			e.Handled = true;
			return;
		}

		e.DragEffects = move ? DragDropEffects.Move : DragDropEffects.Copy;
		e.Handled = true;

		await _dropService.DropFilesAsync(files, destination, move);
	}


	private DirectoryContentItemViewModel? FindFolderAt(Point position) =>
		this
			.GetVisualsAt(position)
			.OfType<StyledElement>()
			.Select(visual => visual.DataContext as DirectoryContentItemViewModel)
			.FirstOrDefault(item => item is { IsFolder: true, FullPath: not null });


	private void SetHighlight(
		DirectoryContentViewModel viewModel,
		DirectoryContentItemViewModel? folder
	)
	{
		if (!ReferenceEquals(_highlightedFolder, folder))
		{
			if (_highlightedFolder != null) _highlightedFolder.IsDropTarget = false;
			_highlightedFolder = folder;
			if (folder != null) folder.IsDropTarget = true;
		}

		var viewHighlighted = folder == null;
		if (_isViewHighlighted != viewHighlighted)
		{
			_isViewHighlighted = viewHighlighted;
			viewModel.IsDropTarget = viewHighlighted;
		}
	}


	private void ClearHighlight(DirectoryContentViewModel? viewModel)
	{
		if (_highlightedFolder != null)
		{
			_highlightedFolder.IsDropTarget = false;
			_highlightedFolder = null;
		}

		if (_isViewHighlighted)
		{
			_isViewHighlighted = false;
			if (viewModel != null) viewModel.IsDropTarget = false;
		}

		Cursor = Cursor.Default;
	}
}
