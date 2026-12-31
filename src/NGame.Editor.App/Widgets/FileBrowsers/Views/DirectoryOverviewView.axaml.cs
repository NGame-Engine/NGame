using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public partial class DirectoryOverviewView : UserControl
{
	private static readonly Cursor DragMoveCursor =
		new(StandardCursorType.DragMove);

	private static readonly Cursor DragCopyCursor =
		new(StandardCursorType.DragCopy);

	private readonly IFileBrowserDropService _dropService;

	private DirectoryViewModel? _highlightedDirectory;


	public DirectoryOverviewView() : this(
		new FileBrowserDropService(NullLogger<FileBrowserDropService>.Instance)
	)
	{
	}


	public DirectoryOverviewView(IFileBrowserDropService dropService)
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
		if (DataContext is not DirectoryOverviewViewModel ||
			FileDropHelper.GetDroppedFiles(e.DataTransfer).Count == 0)
		{
			ClearHighlight();
			e.DragEffects = DragDropEffects.None;
			e.Handled = true;
			return;
		}

		var directory = FindDirectoryAt(e.GetPosition(this));
		if (directory == null)
		{
			ClearHighlight();
			e.DragEffects = DragDropEffects.None;
			e.Handled = true;
			return;
		}

		SetHighlight(directory);
		e.DragEffects = FileDropHelper.GetEffect(e);
		Cursor = FileDropHelper.IsMove(e) ? DragMoveCursor : DragCopyCursor;
		e.Handled = true;
	}


	private void OnDragLeave(object? sender, DragEventArgs e)
	{
		ClearHighlight();
		e.Handled = true;
	}


	private async void OnDrop(object? sender, DragEventArgs e)
	{
		var files = FileDropHelper.GetDroppedFiles(e.DataTransfer);
		var directory = FindDirectoryAt(e.GetPosition(this));
		var move = FileDropHelper.IsMove(e);

		ClearHighlight();

		if (files.Count == 0 || directory == null)
		{
			e.DragEffects = DragDropEffects.None;
			e.Handled = true;
			return;
		}

		e.DragEffects = move ? DragDropEffects.Move : DragDropEffects.Copy;
		e.Handled = true;

		await _dropService.DropFilesAsync(
			files,
			directory.AbsoluteDirectoryPath.PathExport,
			move
		);
	}


	private DirectoryViewModel? FindDirectoryAt(Point position) =>
		this
			.GetVisualsAt(position)
			.OfType<StyledElement>()
			.Select(visual => visual.DataContext as DirectoryViewModel)
			.FirstOrDefault(directory => directory != null);


	private void SetHighlight(DirectoryViewModel directory)
	{
		if (ReferenceEquals(_highlightedDirectory, directory)) return;

		if (_highlightedDirectory != null) _highlightedDirectory.IsDropTarget = false;
		_highlightedDirectory = directory;
		directory.IsDropTarget = true;
	}


	private void ClearHighlight()
	{
		if (_highlightedDirectory != null)
		{
			_highlightedDirectory.IsDropTarget = false;
			_highlightedDirectory = null;
		}

		Cursor = Cursor.Default;
	}
}
