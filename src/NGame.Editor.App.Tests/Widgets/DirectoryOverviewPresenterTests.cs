using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.EditorIcons;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Views;
using NGame.Editor.Core.Projects;
using NSubstitute;
using Singulink.IO;

namespace NGame.Editor.App.Tests.Widgets;



public class DirectoryOverviewPresenterTests : IDisposable
{
	private readonly string _root = Path.Combine(
		Path.GetTempPath(),
		$"ngame-file-browser-{Guid.NewGuid():N}"
	);


	public DirectoryOverviewPresenterTests()
	{
		Directory.CreateDirectory(_root);
	}


	public void Dispose()
	{
		if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
	}


	[Fact]
	public void ShowsOneEntryPerAssetAndStripsTheSidecarSuffix()
	{
		WriteFile("abc.png", "");
		WriteFile("abc.png.ng.json", "{}");
		WriteFile("mysettings.ng.json", "{}");
		WriteFile("solo.png", "");

		var overview = new DirectoryOverviewViewModel();
		var presenter = CreatePresenter(overview);

		presenter.ChangeRootDirectory(DirectoryPath.ParseAbsolute(_root));

		var files = overview.RootDirectory!.Files.ToArray();
		files
			.Select(x => x.DisplayName)
			.Should()
			.BeEquivalentTo(["abc.png", "mysettings", "solo.png"]);

		var assetEntry = files.Single(x => x.DisplayName == "abc.png");
		assetEntry
			.AbsoluteFilePath.PathExport.Should()
			.Be(Path.Combine(_root, "abc.png.ng.json"));
		assetEntry
			.ContentFilePath.Should()
			.Be(Path.Combine(_root, "abc.png"));
	}


	[Fact]
	public void RemovingASidecarShowsTheDataFileAgain()
	{
		WriteFile("abc.png", "");
		WriteFile("abc.png.ng.json", "{}");

		var overview = new DirectoryOverviewViewModel();
		var presenter = CreatePresenter(overview);
		presenter.ChangeRootDirectory(DirectoryPath.ParseAbsolute(_root));

		var sidecarPath = Path.Combine(_root, "abc.png.ng.json");
		File.Delete(sidecarPath);
		presenter.RemovePath(new FileSystemEventArgs(
			WatcherChangeTypes.Deleted,
			_root,
			"abc.png.ng.json"
		));

		overview.RootDirectory!.Files
			.Select(x => x.DisplayName)
			.Should()
			.Equal(["abc.png"]);
	}


	[Fact]
	public void FilteringShowsOnlyDirectoriesContainingMatchingFiles()
	{
		WriteFile("folder-a/alpha.txt", "");
		WriteFile("folder-b/sub/beta.png", "");
		WriteFile("folder-c/gamma.txt", "");

		var overview = new DirectoryOverviewViewModel();
		var presenter = CreatePresenter(overview);
		presenter.ChangeRootDirectory(DirectoryPath.ParseAbsolute(_root));

		overview.SearchFilter = "beta";

		var root = overview.VisibleRootDirectories.Should().ContainSingle().Subject;
		root
			.VisibleDirectories.Select(x => x.Name)
			.Should()
			.Equal(["folder-b"]);
		root.VisibleDirectories[0]
			.VisibleDirectories.Select(x => x.Name)
			.Should()
			.Equal(["sub"]);

		overview.SearchFilter = "";

		root
			.VisibleDirectories.Select(x => x.Name)
			.Should()
			.BeEquivalentTo(["folder-a", "folder-b", "folder-c"]);
	}


	private DirectoryOverviewPresenter CreatePresenter(DirectoryOverviewViewModel overview)
	{
		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns((ISolutionSession?)null);

		return new DirectoryOverviewPresenter(
			NullLogger<DirectoryOverviewPresenter>.Instance,
			overview,
			sessionProvider,
			Substitute.For<IEditorIconImages>()
		);
	}


	private void WriteFile(string name, string content)
	{
		var path = Path.Combine(_root, name);
		var directory = Path.GetDirectoryName(path);
		if (directory != null) Directory.CreateDirectory(directory);

		File.WriteAllText(path, content);
	}
}
