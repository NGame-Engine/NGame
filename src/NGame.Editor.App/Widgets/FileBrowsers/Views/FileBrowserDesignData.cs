using NGame.Editor.App.Widgets.ContextMenus.Views;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public static class FileBrowserDesignData
{
	public static DirectoryContentItemViewModel DirectoryContentItemExample { get; } =
		new();


	public static DirectoryViewModel DirectoryExample { get; } =
		new(
			DirectoryPath.GetAppBase().CombineDirectory("NGame.Assets.Example Folder"),
			new ContextMenuViewModel([])
		)
		{
			Directories =
			{
				new DirectoryViewModel(
					DirectoryPath.GetAppBase().CombineDirectory("Fakefolder"),
					new ContextMenuViewModel([])
				),
				new DirectoryViewModel(
					DirectoryPath.GetAppBase().CombineDirectory("Fakefolder 2"),
					new ContextMenuViewModel([])
				),
				new DirectoryViewModel(
					DirectoryPath.GetAppBase().CombineDirectory("Fakefolder 3"),
					new ContextMenuViewModel([])
				),
			},
			Files =
			{
				new FileViewModel(
					FilePath.ParseAbsolute("NGame.Assets.Example File 1.txt"),
					null
				),
				new FileViewModel(
					FilePath.ParseAbsolute("NGame.Assets.Example File 2.png"),
					null
				),
			},
		};

	public static DirectoryOverviewViewModel DirectoryOverviewExample { get; } =
		new()
		{
			RootDirectory = DirectoryExample,
		};

	public static DirectoryContentViewModel DirectoryContentExample { get; } =
		new()
		{
			DirectoryName = "Selected Parent Folder",
			Items =
			{
				DirectoryContentItemExample,
				DirectoryContentItemExample,
			},
		};


	public static FileBrowserViewModel FileBrowserExample { get; } =
		new(
			DirectoryOverviewExample,
			DirectoryContentExample
		);
}
