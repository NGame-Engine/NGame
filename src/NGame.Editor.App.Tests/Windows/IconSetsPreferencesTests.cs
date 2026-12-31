using AwesomeAssertions;
using NGame.Editor.App.EditorIcons;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.Preferences.PreferencesWindows;
using NGame.Editor.Core.Icons;
using Singulink.IO;

namespace NGame.Editor.App.Tests.Windows;



public class IconSetsPreferencesTests : IDisposable
{
	private readonly string _root = Path.Combine(
		Path.GetTempPath(),
		$"ngame-icon-sets-{Guid.NewGuid():N}"
	);


	public IconSetsPreferencesTests()
	{
		Directory.CreateDirectory(_root);
	}


	public void Dispose()
	{
		if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
	}


	[Fact]
	public void SavesTheReorderedPluginListToTheUserDirectory()
	{
		var directory = DirectoryPath.ParseAbsolute(_root);
		var repository = new IconSetsPreferencesRepository(
			new TestSpecialDirectoryProvider(directory)
		);
		var library = new EditorIconLibrary();
		var firstIcon = new byte[] { 1 };
		var secondIcon = new byte[] { 2 };
		library.Register(
			EditorIconKind.Asset,
			"Game.Asset",
			firstIcon,
			"First.Plugin"
		);
		library.Register(
			EditorIconKind.Asset,
			"Game.Asset",
			secondIcon,
			"Second.Plugin"
		);

		var viewModel = new IconSetsPreferencesViewModel(repository, library);

		viewModel.IconSets.Select(x => x.Name).Should().Equal("First.Plugin", "Second.Plugin");
		viewModel.SelectedIconSet.Should().BeSameAs(viewModel.IconSets[0]);

		viewModel.MoveDown();
		viewModel.IconSets.Select(x => x.Name).Should().Equal("Second.Plugin", "First.Plugin");

		viewModel.Save();

		File.Exists(Path.Combine(_root, "icon-sets.json")).Should().BeTrue();
		repository
			.Load()
			.Should()
			.Equal(["Second.Plugin", "First.Plugin"]);
		library
			.Find(EditorIconKind.Asset, "Game.Asset")
			.Should()
			.BeSameAs(firstIcon);
	}


	private sealed class TestSpecialDirectoryProvider(IAbsoluteDirectoryPath userDirectory)
		: ISpecialDirectoryProvider
	{
		public IAbsoluteDirectoryPath GetUserDirectory() => userDirectory;

		public IAbsoluteDirectoryPath GetSolutionSubfolder(SolutionId solutionId) =>
			throw new NotSupportedException();
	}
}
