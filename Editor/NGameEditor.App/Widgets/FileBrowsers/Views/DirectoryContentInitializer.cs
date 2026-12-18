using System;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using NGameEditor.App.Widgets.FileBrowsers.Services;
using ReactiveUI;

namespace NGameEditor.App.Widgets.FileBrowsers.Views;



public class DirectoryContentInitializer(
	DirectoryContentViewModel directoryContentViewModel,
	DirectoryOverviewViewModel directoryOverviewViewModel,
	IFileBrowserService fileBrowserService
)
{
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
			Icon = "📁",
			Open = ReactiveCommand.Create(() =>
			{
				var selectedDirectories = directoryOverviewViewModel.SelectedDirectories;

				selectedDirectories.Clear();
				selectedDirectories.Add(directoryViewModel);
			})
		};


	private DirectoryContentItemViewModel Map(FileViewModel fileViewModel) =>
		new()
		{
			Name = fileViewModel.Name,
			IsFolder = false,
			Icon =
				fileViewModel.AssetTypeIdentifier == "NGame.SceneAsset"
					? "🏞️"
					: "❔",
			Open = ReactiveCommand.Create(() =>
				fileBrowserService.OpenFile(fileViewModel.AbsoluteFilePath)
			)
		};
}
