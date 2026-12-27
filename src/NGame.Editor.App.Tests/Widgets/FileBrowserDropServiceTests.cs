using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.Core.Plugins;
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
	public void CopiesDroppedFiles()
	{
		_service.DropFiles([_source], _destination, false);

		File.Exists(_source).Should().BeTrue();
		var destination = Path.Combine(_destination, "source.txt");
		File.Exists(destination).Should().BeTrue();
		File.ReadAllText(destination).Should().Be("content");
	}


	[Fact]
	public void MovesDroppedFiles()
	{
		_service.DropFiles([_source], _destination, true);

		File.Exists(_source).Should().BeFalse();
		var destination = Path.Combine(_destination, "source.txt");
		File.Exists(destination).Should().BeTrue();
		File.ReadAllText(destination).Should().Be("content");
	}


	[Fact]
	public void CreatesASidecarWhenCopyingAKnownAssetFile()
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
		var plugins = Substitute.For<IEditorPluginHost>();
		plugins
			.FindAssetDiscriminatorForExtension(".png")
			.Returns(BuiltInDiscriminators.Texture);
		var session = Substitute.For<ISolutionSession>();
		session.Layout.Returns(layout);
		session.Plugins.Returns(plugins);
		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns(session);
		var service = new FileBrowserDropService(
			NullLogger<FileBrowserDropService>.Instance,
			sessionProvider
		);

		service.DropFiles([source], destination, false);

		var sidecarPath = Path.Combine(destination, "hero.png.ng.json");
		File.Exists(sidecarPath).Should().BeTrue();
		var sidecar = File.ReadAllText(sidecarPath);
		sidecar.Should().Contain($"\"$asset\": \"{BuiltInDiscriminators.Texture}\"");
		var expectedId = AssetIdFactory.Create("Game", "Sprites/hero.png.ng.json");
		sidecar.Should().Contain($"\"Id\": \"{expectedId}\"");
	}
}
