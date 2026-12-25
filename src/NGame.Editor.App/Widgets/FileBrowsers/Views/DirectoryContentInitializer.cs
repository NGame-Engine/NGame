using System.Reactive.Linq;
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
	IUiThreadDispatcher uiThreadDispatcher
)
{
	private const double DefaultImageSize = 24;
	private const int PreviewSize = 128;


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
			.TransformMany(x => x.Directories)
			.Transform(Map)
			.Bind(directoryContentViewModel.Items)
			.Subscribe();

		selectedDirectoriesChangeSet
			.TransformMany(x => x.Files)
			.Transform(Map)
			.Bind(directoryContentViewModel.Items)
			.Subscribe();
	}


	private DirectoryContentItemViewModel Map(DirectoryViewModel directoryViewModel) =>
		new()
		{
			Name = directoryViewModel.Name,
			IsFolder = true,
			Image = editorIconImages.Directory,
			ImageSize = DefaultImageSize,
			Open = ReactiveCommand.Create(() =>
			{
				var selectedDirectories = directoryOverviewViewModel.SelectedDirectories;

				selectedDirectories.Clear();
				selectedDirectories.Add(directoryViewModel);
			}),
		};


	private DirectoryContentItemViewModel Map(FileViewModel fileViewModel)
	{
		var item = new DirectoryContentItemViewModel
		{
			Name = fileViewModel.DisplayName,
			FullPath = fileViewModel.AbsoluteFilePath.PathExport,
			IsFolder = false,
			Image = FindIcon(fileViewModel),
			ImageSize = DefaultImageSize,
			Open = ReactiveCommand.Create(() =>
				fileBrowserService.OpenFile(fileViewModel.AbsoluteFilePath)
			),
		};

		StartPreview(item, fileViewModel);
		return item;
	}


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
