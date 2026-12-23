using System.Text.Json;
using AwesomeAssertions;

namespace NGame.Tooling.Tests;



public class AssetSidecarGeneratorTests
{
	[Fact]
	public void CreateMissing_NewDataFile_WritesSidecarWithHeader()
	{
		// Arrange
		var root = Path.Combine(Path.GetTempPath(), $"ngame-sidecar-{Guid.NewGuid():N}");
		Directory.CreateDirectory(root);

		var firstId = Guid.NewGuid();
		var secondId = Guid.NewGuid();
		var ids = new Queue<Guid>([firstId, secondId]);

		var requests = new[]
		{
			new AssetSidecarRequest("a.png.ng.json", "NGame.Engine.Texture"),
			new AssetSidecarRequest("nested/b.png.ng.json", "NGame.Engine.Texture"),
		};

		try
		{
			WriteFile(root, "a.png");
			WriteFile(root, "nested/b.png");

			// Act
			var createdPaths =
				AssetSidecarGenerator.CreateMissing(root, "Test", requests, _ => ids.Dequeue());

			// Assert
			createdPaths.Should().Equal("a.png.ng.json", "nested/b.png.ng.json");

			using var first = ReadJson(root, "a.png.ng.json");
			first.RootElement.GetProperty("$schema").GetString()
				.Should().Be(AssetSidecarGenerator.SchemaUrl);
			first.RootElement.GetProperty("$asset").GetString()
				.Should().Be("NGame.Engine.Texture");
			Guid.Parse(first.RootElement.GetProperty("Id").GetString()!)
				.Should().Be(firstId);

			using var second = ReadJson(root, "nested/b.png.ng.json");
			Guid.Parse(second.RootElement.GetProperty("Id").GetString()!)
				.Should().Be(secondId);
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void CreateMissing_ExistingSidecar_IsNotTouchedAndSecondRunIsEmpty()
	{
		// Arrange
		var root = Path.Combine(Path.GetTempPath(), $"ngame-sidecar-{Guid.NewGuid():N}");
		Directory.CreateDirectory(root);

		const string existingContent = """{ "Id": "631B6B4C-9E8D-4C5A-9C3D-0B0E5F1A2B3C" }""";
		var requests = new[] { new AssetSidecarRequest("a.png.ng.json", "NGame.Engine.Texture") };

		try
		{
			WriteFile(root, "a.png");
			WriteFile(root, "b.png");
			File.WriteAllText(Path.Combine(root, "a.png.ng.json"), existingContent);

			// Act
			var existingRun = AssetSidecarGenerator.CreateMissing(root, "Test", requests);
			var freshRequest = new[] { new AssetSidecarRequest("b.png.ng.json", "NGame.Engine.Texture") };
			var freshRun = AssetSidecarGenerator.CreateMissing(root, "Test", freshRequest);
			var repeatRun = AssetSidecarGenerator.CreateMissing(root, "Test", freshRequest);

			// Assert
			existingRun.Should().BeEmpty();
			File.ReadAllText(Path.Combine(root, "a.png.ng.json")).Should().Be(existingContent);

			freshRun.Should().Equal("b.png.ng.json");
			repeatRun.Should().BeEmpty();
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void CreateMissing_WithoutIdFactory_KeepsIdWhenSidecarIsRegenerated()
	{
		// Arrange
		var root = Path.Combine(Path.GetTempPath(), $"ngame-sidecar-{Guid.NewGuid():N}");
		Directory.CreateDirectory(root);

		var requests = new[] { new AssetSidecarRequest("a.png.ng.json", "NGame.Engine.Texture") };
		var sidecarPath = Path.Combine(root, "a.png.ng.json");

		try
		{
			WriteFile(root, "a.png");

			// Act
			AssetSidecarGenerator.CreateMissing(root, "Test", requests);
			var firstId = ReadId(sidecarPath);

			File.Delete(sidecarPath);
			AssetSidecarGenerator.CreateMissing(root, "Test", requests);
			var regeneratedId = ReadId(sidecarPath);

			// Assert
			regeneratedId.Should().Be(firstId);
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void CreateMissing_WithoutIdFactory_OtherPackGetsDifferentId()
	{
		// Arrange
		var firstRoot = Path.Combine(Path.GetTempPath(), $"ngame-sidecar-{Guid.NewGuid():N}");
		var secondRoot = Path.Combine(Path.GetTempPath(), $"ngame-sidecar-{Guid.NewGuid():N}");
		Directory.CreateDirectory(firstRoot);
		Directory.CreateDirectory(secondRoot);

		var requests = new[] { new AssetSidecarRequest("a.png.ng.json", "NGame.Engine.Texture") };

		try
		{
			WriteFile(firstRoot, "a.png");
			WriteFile(secondRoot, "a.png");

			// Act
			AssetSidecarGenerator.CreateMissing(firstRoot, "First", requests);
			AssetSidecarGenerator.CreateMissing(secondRoot, "Second", requests);

			// Assert
			ReadId(Path.Combine(firstRoot, "a.png.ng.json"))
				.Should().NotBe(ReadId(Path.Combine(secondRoot, "a.png.ng.json")));
		}
		finally
		{
			Directory.Delete(firstRoot, true);
			Directory.Delete(secondRoot, true);
		}
	}


	[Fact]
	public void ReadFromFile_ParsesPathAndDiscriminator()
	{
		// Arrange
		var path = Path.Combine(Path.GetTempPath(), $"ngame-sidecars-{Guid.NewGuid():N}.txt");

		try
		{
			File.WriteAllLines(
				path,
				[
					"a.png.ng.json|NGame.Engine.Texture",
					"nested/b.wav.ng.json|NGame.Engine.AudioClip",
				]
			);

			// Act
			var requests = AssetSidecarRequestList.ReadFromFile(path);

			// Assert
			requests.Should().Equal(
				new AssetSidecarRequest("a.png.ng.json", "NGame.Engine.Texture"),
				new AssetSidecarRequest("nested/b.wav.ng.json", "NGame.Engine.AudioClip")
			);
		}
		finally
		{
			File.Delete(path);
		}
	}


	private static void WriteFile(string root, string relativePath)
	{
		var path = Path.Combine(root, relativePath);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllBytes(path, [0]);
	}


	private static JsonDocument ReadJson(string root, string relativePath) =>
		JsonDocument.Parse(File.ReadAllText(Path.Combine(root, relativePath)));


	private static Guid ReadId(string sidecarPath)
	{
		using var document = JsonDocument.Parse(File.ReadAllText(sidecarPath));

		return Guid.Parse(document.RootElement.GetProperty("Id").GetString()!);
	}
}
