using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Editor.App.Widgets.FileBrowsers.Services;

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
}
