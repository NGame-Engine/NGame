using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Dialogs;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Projects;
using NGame.Engine;
using NGame.Tooling;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class FileDropUndoTests : IDisposable
{
	private readonly string _root = Path.Combine(
		Path.GetTempPath(),
		$"ngame-file-drop-undo-{Guid.NewGuid():N}"
	);

	private readonly string _projectDirectory;
	private readonly string _destination;
	private readonly string _source;


	public FileDropUndoTests()
	{
		_projectDirectory = Path.Combine(_root, "project");
		_destination = Path.Combine(_projectDirectory, "Assets");
		_source = Path.Combine(_root, "source.txt");
		Directory.CreateDirectory(_destination);
		File.WriteAllText(_source, "content");
	}


	public void Dispose()
	{
		if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
	}


	[Fact]
	public async Task CopyUndoDeletesAndRedoRestores()
	{
		var history = new EditorHistory();
		var service = CreateService(history, _projectDirectory);

		await service.DropFilesAsync([_source], _destination, false);
		var destinationPath = Path.Combine(_destination, "source.txt");
		File.Exists(destinationPath).Should().BeTrue();

		await history.UndoAsync();

		File.Exists(destinationPath).Should().BeFalse();
		File.Exists(_source).Should().BeTrue();

		await history.RedoAsync();

		File.Exists(destinationPath).Should().BeTrue();
		File.ReadAllText(destinationPath).Should().Be("content");
	}


	[Fact]
	public async Task CopyOverwriteUndoRestoresTheOverwrittenFile()
	{
		var destinationPath = Path.Combine(_destination, "source.txt");
		File.WriteAllText(destinationPath, "old");
		var history = new EditorHistory();
		var overwrite = Substitute.For<IFileOverwriteConfirmation>();
		overwrite.ConfirmOverwriteAsync(Arg.Any<IReadOnlyList<string>>()).Returns(true);
		var service = CreateService(history, _projectDirectory, overwriteConfirmation: overwrite);

		await service.DropFilesAsync([_source], _destination, false);
		File.ReadAllText(destinationPath).Should().Be("content");

		await history.UndoAsync();

		File.ReadAllText(destinationPath).Should().Be("old");
	}


	[Fact]
	public async Task MoveUndoFromOutsideProjectAsksAndMovesBack()
	{
		var history = new EditorHistory();
		var confirmation = Substitute.For<IFileMoveBackConfirmation>();
		confirmation
			.ConfirmAsync(
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<bool>()
			)
			.Returns(MoveBackDecision.MoveBack);
		var service = CreateService(
			history,
			_projectDirectory,
			moveBackConfirmation: confirmation
		);
		var destinationPath = Path.Combine(_destination, "source.txt");

		await service.DropFilesAsync([_source], _destination, true);
		File.Exists(_source).Should().BeFalse();

		await history.UndoAsync();

		File.Exists(_source).Should().BeTrue();
		File.ReadAllText(_source).Should().Be("content");
		File.Exists(destinationPath).Should().BeFalse();
		await confirmation
			.Received(1)
			.ConfirmAsync(
				"source.txt",
				destinationPath,
				_source,
				false
			);

		await history.RedoAsync();

		File.Exists(_source).Should().BeFalse();
		File.Exists(destinationPath).Should().BeTrue();
	}


	[Fact]
	public async Task MoveUndoOutsideProjectCanBeCancelled()
	{
		var history = new EditorHistory();
		var confirmation = Substitute.For<IFileMoveBackConfirmation>();
		confirmation
			.ConfirmAsync(
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<bool>()
			)
			.Returns(MoveBackDecision.Cancel);
		var service = CreateService(
			history,
			_projectDirectory,
			moveBackConfirmation: confirmation
		);
		var destinationPath = Path.Combine(_destination, "source.txt");

		await service.DropFilesAsync([_source], _destination, true);
		await history.UndoAsync();

		File.Exists(_source).Should().BeFalse();
		File.Exists(destinationPath).Should().BeTrue();
		history.CanUndo.Should().BeTrue();
		history.CanRedo.Should().BeFalse();
	}


	[Fact]
	public async Task MoveUndoOutsideProjectCanOnlyDeleteTheDroppedFile()
	{
		var history = new EditorHistory();
		var confirmation = Substitute.For<IFileMoveBackConfirmation>();
		confirmation
			.ConfirmAsync(
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<bool>()
			)
			.Returns(MoveBackDecision.DeleteOnly);
		var service = CreateService(
			history,
			_projectDirectory,
			moveBackConfirmation: confirmation
		);
		var destinationPath = Path.Combine(_destination, "source.txt");

		await service.DropFilesAsync([_source], _destination, true);
		await history.UndoAsync();

		File.Exists(_source).Should().BeFalse();
		File.Exists(destinationPath).Should().BeFalse();

		await history.RedoAsync();

		File.Exists(_source).Should().BeFalse();
		File.Exists(destinationPath).Should().BeTrue();
		File.ReadAllText(destinationPath).Should().Be("content");
	}


	[Fact]
	public async Task MoveUndoWarnsWhenTargetAlreadyExists()
	{
		var history = new EditorHistory();
		var confirmation = Substitute.For<IFileMoveBackConfirmation>();
		confirmation
			.ConfirmAsync(
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<bool>()
			)
			.Returns(MoveBackDecision.MoveBack);
		var service = CreateService(
			history,
			_projectDirectory,
			moveBackConfirmation: confirmation
		);

		await service.DropFilesAsync([_source], _destination, true);
		File.WriteAllText(_source, "replacement");

		await history.UndoAsync();

		await confirmation
			.Received(1)
			.ConfirmAsync(
				"source.txt",
				Path.Combine(_destination, "source.txt"),
				_source,
				true
			);
		File.ReadAllText(_source).Should().Be("content");
	}


	[Fact]
	public async Task MoveInsideProjectUndoesWithoutConfirmation()
	{
		var internalSource = Path.Combine(_projectDirectory, "Other", "source.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(internalSource)!);
		File.WriteAllText(internalSource, "content");
		var history = new EditorHistory();
		var confirmation = Substitute.For<IFileMoveBackConfirmation>();
		confirmation
			.ConfirmAsync(
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<bool>()
			)
			.Returns(MoveBackDecision.Cancel);
		var service = CreateService(
			history,
			_projectDirectory,
			moveBackConfirmation: confirmation
		);

		await service.DropFilesAsync([internalSource], _destination, true);
		await history.UndoAsync();

		File.Exists(internalSource).Should().BeTrue();
		File.Exists(Path.Combine(_destination, "source.txt")).Should().BeFalse();
		await confirmation
			.DidNotReceive()
			.ConfirmAsync(
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<string>(),
				Arg.Any<bool>()
			);
	}


	[Fact]
	public async Task CopySidecarIsDeletedOnUndoAndRestoredOnRedo()
	{
		var projectDirectory = Path.Combine(_root, "sidecar-project");
		var destination = Path.Combine(projectDirectory, "Sprites");
		var source = Path.Combine(_root, "hero.png");
		Directory.CreateDirectory(destination);
		File.WriteAllBytes(source, [1, 2, 3]);
		var types = new ProjectTypes(
			[],
			[],
			new Dictionary<string, string>
			{
				[".png"] = BuiltInDiscriminators.Texture,
			}
		);
		var history = new EditorHistory();
		var service = CreateService(history, projectDirectory, types);
		var sidecarPath = Path.Combine(destination, "hero.png.ng.json");

		await service.DropFilesAsync([source], destination, false);
		File.Exists(sidecarPath).Should().BeTrue();
		var originalSidecar = File.ReadAllText(sidecarPath);

		await history.UndoAsync();

		File.Exists(Path.Combine(destination, "hero.png")).Should().BeFalse();
		File.Exists(sidecarPath).Should().BeFalse();

		await history.RedoAsync();

		File.Exists(Path.Combine(destination, "hero.png")).Should().BeTrue();
		File.Exists(sidecarPath).Should().BeTrue();
		File.ReadAllText(sidecarPath).Should().Be(originalSidecar);
	}


	private static FileBrowserDropService CreateService(
		IEditorHistory history,
		string projectDirectory,
		ProjectTypes? types = null,
		IFileOverwriteConfirmation? overwriteConfirmation = null,
		IFileMoveBackConfirmation? moveBackConfirmation = null
	)
	{
		var layout = new SolutionLayout(
			Path.Combine(projectDirectory, "Game.slnx"),
			[new SolutionProject(Path.Combine(projectDirectory, "Game.csproj"), true)]
		);
		var session = Substitute.For<ISolutionSession>();
		session.Layout.Returns(layout);
		session.Types.Returns(types ?? new ProjectTypes([], []));
		session.Documents.Returns(Substitute.For<IEditorDocumentStore>());
		session.Assets.Returns(Substitute.For<IAssetFileIndex>());
		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns(session);

		return new FileBrowserDropService(
			NullLogger<FileBrowserDropService>.Instance,
			sessionProvider,
			overwriteConfirmation,
			history,
			moveBackConfirmation
		);
	}
}
