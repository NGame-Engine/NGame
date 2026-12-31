using System.Reactive.Linq;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using DynamicData;
using DynamicData.Binding;
using NGame.Editor;
using NGame.Editor.App.EditorIcons;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.Core.Icons;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentInitializer(
	DirectoryContentViewModel directoryContentViewModel,
	DirectoryOverviewViewModel directoryOverviewViewModel,
	IFileBrowserService fileBrowserService,
	IEditorIconImages editorIconImages,
	IEditorPreviewImages editorPreviewImages,
	ISolutionSessionProvider sessionProvider,
	IUiThreadDispatcher uiThreadDispatcher,
	FileBrowserViewModel fileBrowserViewModel
)
{
	private const int PreviewSize = 128;
	private const double ListItemWidth = 160;


	public void Create()
	{
		var selectedDirectoriesChangeSet =
			directoryOverviewViewModel
				.SelectedDirectories
				.ToObservableChangeSet();

		selectedDirectoriesChangeSet
			.ToCollection()
			.Select(x =>
				x.Aggregate<DirectoryViewModel, string>("",
					(s, model) =>
						string.IsNullOrEmpty(s)
							? model.Name
							: $"{s}, {model.Name}"
				)
			)
			.BindTo(directoryContentViewModel, x => x.DirectoryName);

		selectedDirectoriesChangeSet
			.ToCollection()
			.Select(x =>
				x.FirstOrDefault() is { } directory
					? Path.TrimEndingDirectorySeparator(
						directory.AbsoluteDirectoryPath.PathExport
					)
					: null
			)
			.BindTo(directoryContentViewModel, x => x.CurrentDirectoryPath);

		selectedDirectoriesChangeSet
			.TransformMany(x => x.Directories)
			.Transform(Map)
			.Bind(directoryContentViewModel.AllDirectories)
			.Subscribe();

		selectedDirectoriesChangeSet
			.TransformMany(x => x.Files)
			.Transform(Map)
			.Bind(directoryContentViewModel.AllFiles)
			.Subscribe();

		fileBrowserViewModel
			.WhenAnyValue(x => x.SearchFilter)
			.Subscribe(filter => directoryContentViewModel.SearchFilter = filter);

		fileBrowserViewModel
			.WhenAnyValue(x => x.ViewMode)
			.Subscribe(ApplyViewMode);
	}


	private DirectoryContentItemViewModel Map(DirectoryViewModel directoryViewModel)
	{
		var mode = fileBrowserViewModel.ViewMode;

		return new DirectoryContentItemViewModel
		{
			Name = directoryViewModel.Name,
			FullPath = Path.TrimEndingDirectorySeparator(
				directoryViewModel.AbsoluteDirectoryPath.PathExport
			),
			IsFolder = true,
			Image = editorIconImages.Directory,
			ImageSize = GetImageSize(mode),
			ItemOrientation = GetItemOrientation(mode),
			ItemWidth = GetItemWidth(mode),
			TruncateName = true,
			Open = ReactiveCommand.Create(() =>
			{
				var selectedDirectories = directoryOverviewViewModel.SelectedDirectories;

				selectedDirectories.Clear();
				selectedDirectories.Add(directoryViewModel);
			}),
		};
	}


	private DirectoryContentItemViewModel Map(FileViewModel fileViewModel)
	{
		var mode = fileBrowserViewModel.ViewMode;
		var item = new DirectoryContentItemViewModel
		{
			Name = fileViewModel.DisplayName,
			FullPath = fileViewModel.AbsoluteFilePath.PathExport,
			IsFolder = false,
			Image = FindIcon(fileViewModel),
			ImageSize = GetImageSize(mode),
			ItemOrientation = GetItemOrientation(mode),
			ItemWidth = GetItemWidth(mode),
			TruncateName = true,
			Open = ReactiveCommand.Create(() =>
				fileBrowserService.OpenFile(fileViewModel.AbsoluteFilePath)
			),
		};

		StartPreview(item, fileViewModel);
		return item;
	}


	private void ApplyViewMode(FileBrowserViewMode mode)
	{
		var imageSize = GetImageSize(mode);
		var orientation = GetItemOrientation(mode);
		var itemWidth = GetItemWidth(mode);

		foreach (var item in directoryContentViewModel.AllDirectories.Concat(
			directoryContentViewModel.AllFiles
		))
		{
			item.ImageSize = imageSize;
			item.ItemOrientation = orientation;
			item.ItemWidth = itemWidth;
			item.TruncateName = true;
		}
	}


	private static double GetImageSize(FileBrowserViewMode mode) => mode switch
	{
		FileBrowserViewMode.BigIcons => 48,
		FileBrowserViewMode.List => 16,
		_ => 48,
	};


	private static double GetItemWidth(FileBrowserViewMode mode) =>
		mode == FileBrowserViewMode.List ? ListItemWidth : double.NaN;


	private static Orientation GetItemOrientation(FileBrowserViewMode mode) =>
		mode == FileBrowserViewMode.List
			? Orientation.Horizontal
			: Orientation.Vertical;


	private Bitmap FindIcon(FileViewModel fileViewModel)
	{
		var extension = Path.GetExtension(fileViewModel.DisplayName);
		var image = fileViewModel.AssetTypeIdentifier is { } discriminator
			? editorIconImages.Find(EditorIconKind.Asset, discriminator)
			: null;

		if (image == null && !string.IsNullOrEmpty(extension))
		{
			image = editorIconImages.Find(EditorIconKind.File, extension);
		}

		return image ?? editorIconImages.Unknown;
	}


	private void StartPreview(
		DirectoryContentItemViewModel item,
		FileViewModel fileViewModel
	)
	{
		var session = sessionProvider.Current;
		if (session == null) return;

		var extension = Path.GetExtension(fileViewModel.DisplayName);
		EditorPreviewProvider? provider = null;

		if (fileViewModel.AssetTypeIdentifier is { } discriminator)
		{
			provider = session.Plugins.FindAssetPreviewProvider(discriminator);
		}

		if (provider == null && !string.IsNullOrEmpty(extension))
		{
			provider = session.Plugins.FindFilePreviewProvider(extension);
		}

		if (provider == null) return;

		_ = LoadPreviewAsync(item, fileViewModel, provider);
	}


	private async Task LoadPreviewAsync(
		DirectoryContentItemViewModel item,
		FileViewModel fileViewModel,
		EditorPreviewProvider provider
	)
	{
		var preview = await editorPreviewImages.GetAsync(
			fileViewModel.ContentFilePath,
			fileViewModel.AssetTypeIdentifier,
			PreviewSize,
			provider,
			CancellationToken.None
		);

		if (preview == null) return;

		uiThreadDispatcher.DoOnUiThread(() => item.Image = preview);
	}
}
