using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.Core.Projects;
using NGame.Engine;
using NGame.Tooling;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class FileBrowserDropServiceTests : IDisposable
{
	private readonly string _root = Path.Combine(
		Path.GetTempPath(),
		$"ngame-file-drop-{Guid.NewGuid():N}"
	);

	private readonly string _destination;
	private readonly string _source;
	private readonly FileBrowserDropService _service =
		new(NullLogger<FileBrowserDropService>.Instance);


	public FileBrowserDropServiceTests()
	{
		_destination = Path.Combine(_root, "destination");
		_source = Path.Combine(_root, "source.txt");
		Directory.CreateDirectory(_destination);
		File.WriteAllText(_source, "content");
	}


	public void Dispose()
	{
		if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
	}


	[Fact]
	public async Task CopiesDroppedFiles()
	{
		await _service.DropFilesAsync([_source], _destination, false);

		File.Exists(_source).Should().BeTrue();
		var destination = Path.Combine(_destination, "source.txt");
		File.Exists(destination).Should().BeTrue();
		File.ReadAllText(destination).Should().Be("content");
	}


	[Fact]
	public async Task MovesDroppedFiles()
	{
		await _service.DropFilesAsync([_source], _destination, true);

		File.Exists(_source).Should().BeFalse();
		var destination = Path.Combine(_destination, "source.txt");
		File.Exists(destination).Should().BeTrue();
		File.ReadAllText(destination).Should().Be("content");
	}


	[Fact]
	public async Task OverwriteIsCancelledWhenTheUserDeclines()
	{
		var destination = Path.Combine(_destination, "source.txt");
		File.WriteAllText(destination, "old");
		var confirmation = Substitute.For<IFileOverwriteConfirmation>();
		confirmation
			.ConfirmOverwriteAsync(Arg.Any<IReadOnlyList<string>>())
			.Returns(false);
		var service = new FileBrowserDropService(
			NullLogger<FileBrowserDropService>.Instance,
			overwriteConfirmation: confirmation
		);

		await service.DropFilesAsync([_source], _destination, false);

		File.ReadAllText(destination).Should().Be("old");
		await confirmation
			.Received(1)
			.ConfirmOverwriteAsync(Arg.Is<IReadOnlyList<string>>(paths =>
				paths.Count == 1 && paths[0] == destination
			));
	}


	[Fact]
	public async Task OverwriteProceedsWhenTheUserConfirms()
	{
		var destination = Path.Combine(_destination, "source.txt");
		File.WriteAllText(destination, "old");
		var confirmation = Substitute.For<IFileOverwriteConfirmation>();
		confirmation
			.ConfirmOverwriteAsync(Arg.Any<IReadOnlyList<string>>())
			.Returns(true);
		var service = new FileBrowserDropService(
			NullLogger<FileBrowserDropService>.Instance,
			overwriteConfirmation: confirmation
		);

		await service.DropFilesAsync([_source], _destination, false);

		File.ReadAllText(destination).Should().Be("content");
	}


	[Fact]
	public async Task CreatesASidecarWhenCopyingAKnownAssetFile()
	{
		var projectDirectory = Path.Combine(_root, "project");
		var destination = Path.Combine(projectDirectory, "Sprites");
		var source = Path.Combine(_root, "hero.png");
		Directory.CreateDirectory(projectDirectory);
		File.WriteAllBytes(source, [1, 2, 3]);

		var layout = new SolutionLayout(
			Path.Combine(projectDirectory, "Game.slnx"),
			[new SolutionProject(Path.Combine(projectDirectory, "Game.csproj"), true)]
		);
		var session = Substitute.For<ISolutionSession>();
		session.Layout.Returns(layout);
		session.Types.Returns(new ProjectTypes(
			[],
			[],
			new Dictionary<string, string>
			{
				[".png"] = BuiltInDiscriminators.Texture,
			}
		));
		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns(session);
		var service = new FileBrowserDropService(
			NullLogger<FileBrowserDropService>.Instance,
			sessionProvider
		);

		await service.DropFilesAsync([source], destination, false);

		var sidecarPath = Path.Combine(destination, "hero.png.ng.json");
		File.Exists(sidecarPath).Should().BeTrue();
		var sidecar = File.ReadAllText(sidecarPath);
		sidecar.Should().Contain($"\"$asset\": \"{BuiltInDiscriminators.Texture}\"");
		var expectedId = AssetIdFactory.Create("Game", "Sprites/hero.png.ng.json");
		sidecar.Should().Contain($"\"Id\": \"{expectedId}\"");
	}
}
