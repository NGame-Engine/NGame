using Avalonia.Layout;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.EditorIcons;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.Core.Projects;
using NSubstitute;
using Singulink.IO;

namespace NGame.Editor.App.Tests.Widgets;



public class DirectoryContentInitializerTests : IDisposable
{
	private readonly string _root = Path.Combine(
		Path.GetTempPath(),
		$"ngame-file-content-{Guid.NewGuid():N}"
	);


	public DirectoryContentInitializerTests()
	{
		Directory.CreateDirectory(_root);
	}


	public void Dispose()
	{
		if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
	}


	[Fact]
	public void FiltersFilesAndAppliesSelectedViewMode()
	{
		WriteFile("alpha.txt", "");
		WriteFile("gamma.txt", "");
		WriteFile("sub/beta.txt", "");

		var overview = new DirectoryOverviewViewModel();
		var content = new DirectoryContentViewModel();
		var browser = new FileBrowserViewModel(overview, content);
		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns((ISolutionSession?)null);

		var presenter = new DirectoryOverviewPresenter(
			NullLogger<DirectoryOverviewPresenter>.Instance,
			overview,
			sessionProvider,
			Substitute.For<IEditorIconImages>()
		);
		presenter.ChangeRootDirectory(DirectoryPath.ParseAbsolute(_root));

		var initializer = new DirectoryContentInitializer(
			content,
			overview,
			Substitute.For<IFileBrowserService>(),
			Substitute.For<IEditorIconImages>(),
			Substitute.For<IEditorPreviewImages>(),
			sessionProvider,
			Substitute.For<IUiThreadDispatcher>(),
			browser
		);
		initializer.Create();

		overview.SelectedDirectories.Add(overview.RootDirectory!);

		content.CurrentDirectoryPath.Should().Be(_root);
		content
			.Items.Single(x => x.Name == "sub")
			.FullPath.Should()
			.Be(Path.Combine(_root, "sub"));

		content.Items
			.Select(x => x.DisplayName)
			.Should()
			.BeEquivalentTo(["alpha.txt", "gamma.txt", "sub"]);

		browser.SearchFilter = "ALPHA";

		content
			.Items.Select(x => x.DisplayName)
			.Should()
			.Equal(["alpha.txt"]);

		browser.SearchFilter = "";

		browser.ViewMode = FileBrowserViewMode.BigIcons;

		content
			.Items.Should()
			.OnlyContain(x =>
				x.ImageSize == 48 && x.ItemOrientation == Orientation.Vertical
			);

		browser.ViewMode = FileBrowserViewMode.List;

		content
			.Items.Should()
			.OnlyContain(x =>
				x.ImageSize == 16 &&
				x.ItemOrientation == Orientation.Horizontal &&
				x.ItemWidth == 160
			);

		browser.ViewMode = FileBrowserViewMode.BigIcons;

		content
			.Items.Should()
			.OnlyContain(x =>
				x.ImageSize == 48 && x.ItemOrientation == Orientation.Vertical
			);
	}


	[Fact]
	public void TruncatesLongNamesOnlyWhenRequested()
	{
		var item = new DirectoryContentItemViewModel
		{
			Name = "abcdefghijk.txt",
		};

		item.DisplayName.Should().Be("abcdefghijk.txt");
		item.FullDisplayName.Should().Be("abcdefghijk.txt");

		item.TruncateName = true;
		item.DisplayName.Should().Be("abcdefghij...");

		item.TruncateName = false;
		item.DisplayName.Should().Be("abcdefghijk.txt");
	}


	private void WriteFile(string name, string content)
	{
		var path = Path.Combine(_root, name);
		var directory = Path.GetDirectoryName(path);
		if (directory != null) Directory.CreateDirectory(directory);

		File.WriteAllText(path, content);
	}
}
