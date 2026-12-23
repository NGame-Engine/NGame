using System.Text.Json;
using AwesomeAssertions;

namespace NGame.Tooling.Tests;



public class AssetIndexerTests
{
	[Fact]
	public void Index_CopiesAssetsAndWritesManifest()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var heroId = Guid.NewGuid();
		var sceneId = Guid.NewGuid();

		try
		{
			WriteFile(root, "sprites/hero.png", "png-bytes");
			WriteFile(root, "sprites/hero.png.ng.json", Sidecar(heroId));
			WriteFile(root, "scenes/entry.ng.json", Sidecar(sceneId));

			var entries = new[]
			{
				new AssetIndexEntry(
					"sprites/hero.png.ng.json",
					"sprites/hero.png",
					"",
					"",
					""
				),
				new AssetIndexEntry("scenes/entry.ng.json", "", "", "", ""),
			};

			// Act
			var count = new AssetIndexer().Index(root, output, entries);

			// Assert
			count.Should().Be(2);

			File.ReadAllText(Path.Combine(output, "sprites/hero.png"))
				.Should().Be("png-bytes");
			File.Exists(Path.Combine(output, "sprites/hero.png.ng.json")).Should().BeTrue();
			File.Exists(Path.Combine(output, "scenes/entry.ng.json")).Should().BeTrue();

			using var manifest = ReadManifest(output);
			var assets = manifest.RootElement.GetProperty("assets");

			assets.GetArrayLength().Should().Be(2);
			assets[0].GetProperty("json").GetString().Should().Be("scenes/entry.ng.json");
			assets[0].TryGetProperty("data", out _).Should().BeFalse();
			assets[1].GetProperty("json").GetString().Should().Be("sprites/hero.png.ng.json");
			assets[1].GetProperty("data").GetString().Should().Be("sprites/hero.png");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_NestedData_PackPathsUseSlashSeparators()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var id = Guid.NewGuid();

		try
		{
			WriteFile(root, "sprites/directions/hero.png", "png-bytes");
			WriteFile(root, "sprites/directions/hero.png.ng.json", Sidecar(id));

			var entries = new[]
			{
				new AssetIndexEntry(
					"sprites/directions/hero.png.ng.json",
					"sprites/directions/hero.png",
					"",
					"",
					""
				),
			};

			// Act
			new AssetIndexer().Index(root, output, entries);

			// Assert
			using var manifest = ReadManifest(output);
			var asset = manifest.RootElement.GetProperty("assets")[0];
			asset.GetProperty("json").GetString()
				.Should().Be("sprites/directions/hero.png.ng.json");
			asset.GetProperty("data").GetString()
				.Should().Be("sprites/directions/hero.png");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_CompiledFile_ReplacesDataSource()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var id = Guid.NewGuid();

		try
		{
			WriteFile(root, "icons/logo.svg", "svg-text");
			WriteFile(root, "icons/logo.svg.ng.json", Sidecar(id));
			WriteFile(root, "obj/compiled/logo.png", "compiled-png");

			var entries = new[]
			{
				new AssetIndexEntry(
					"icons/logo.svg.ng.json",
					"icons/logo.svg",
					"obj/compiled/logo.png",
					"",
					""
				),
			};

			// Act
			new AssetIndexer().Index(root, output, entries);

			// Assert
			File.ReadAllText(Path.Combine(output, "icons/logo.png"))
				.Should().Be("compiled-png");
			File.Exists(Path.Combine(output, "icons/logo.svg")).Should().BeFalse();
			File.Exists(Path.Combine(output, "icons/logo.svg.ng.json")).Should().BeTrue();

			using var manifest = ReadManifest(output);
			var asset = manifest.RootElement.GetProperty("assets")[0];
			asset.GetProperty("json").GetString().Should().Be("icons/logo.svg.ng.json");
			asset.GetProperty("data").GetString().Should().Be("icons/logo.png");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_Links_OverridePackPaths()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var id = Guid.NewGuid();

		try
		{
			WriteFile(root, "shared/icon.png", "icon-bytes");
			WriteFile(root, "shared/icon.png.ng.json", Sidecar(id));

			var entries = new[]
			{
				new AssetIndexEntry(
					"shared/icon.png.ng.json",
					"shared/icon.png",
					"",
					"ui/icon.png.ng.json",
					"ui/icon.png"
				),
			};

			// Act
			new AssetIndexer().Index(root, output, entries);

			// Assert
			File.ReadAllText(Path.Combine(output, "ui/icon.png")).Should().Be("icon-bytes");
			File.Exists(Path.Combine(output, "ui/icon.png.ng.json")).Should().BeTrue();

			using var manifest = ReadManifest(output);
			var asset = manifest.RootElement.GetProperty("assets")[0];
			asset.GetProperty("json").GetString().Should().Be("ui/icon.png.ng.json");
			asset.GetProperty("data").GetString().Should().Be("ui/icon.png");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_DataLinkWithoutJsonLink_DerivesJsonPath()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var id = Guid.NewGuid();

		try
		{
			WriteFile(root, "shared/icon.png", "icon-bytes");
			WriteFile(root, "shared/icon.png.ng.json", Sidecar(id));

			var entries = new[]
			{
				new AssetIndexEntry(
					"shared/icon.png.ng.json",
					"shared/icon.png",
					"",
					"",
					"ui/icon.png"
				),
			};

			// Act
			new AssetIndexer().Index(root, output, entries);

			// Assert
			File.Exists(Path.Combine(output, "ui/icon.png.ng.json")).Should().BeTrue();

			using var manifest = ReadManifest(output);
			var asset = manifest.RootElement.GetProperty("assets")[0];
			asset.GetProperty("json").GetString().Should().Be("ui/icon.png.ng.json");
			asset.GetProperty("data").GetString().Should().Be("ui/icon.png");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_UnchangedInput_DoesNotTouchManifestOrFiles()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var manifestPath = Path.Combine(output, AssetIndexer.ManifestFileName);
		var oldTimestamp = DateTime.UtcNow.AddDays(-1);
		var entries = new[]
		{
			new AssetIndexEntry("asset.ng.json", "asset.bin", "", "", ""),
		};

		try
		{
			WriteFile(root, "asset.bin", "bytes");
			WriteFile(root, "asset.ng.json", Sidecar(Guid.NewGuid()));

			new AssetIndexer().Index(root, output, entries);
			File.SetLastWriteTimeUtc(manifestPath, oldTimestamp);

			// Act
			new AssetIndexer().Index(root, output, entries);

			// Assert
			File.GetLastWriteTimeUtc(manifestPath).Should().Be(oldTimestamp);
			File.ReadAllText(Path.Combine(output, "asset.bin")).Should().Be("bytes");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_DataOnlyChange_CopiesFileAndKeepsManifest()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var manifestPath = Path.Combine(output, AssetIndexer.ManifestFileName);
		var oldTimestamp = DateTime.UtcNow.AddDays(-1);
		var entries = new[]
		{
			new AssetIndexEntry("asset.ng.json", "asset.bin", "", "", ""),
		};

		try
		{
			WriteFile(root, "asset.bin", "first");
			WriteFile(root, "asset.ng.json", Sidecar(Guid.NewGuid()));
			new AssetIndexer().Index(root, output, entries);
			File.SetLastWriteTimeUtc(manifestPath, oldTimestamp);

			WriteFile(root, "asset.bin", "second");

			// Act
			new AssetIndexer().Index(root, output, entries);

			// Assert
			File.ReadAllText(Path.Combine(output, "asset.bin")).Should().Be("second");
			File.GetLastWriteTimeUtc(manifestPath).Should().Be(oldTimestamp);
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_RemovedAsset_IsPruned()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var remaining = new[]
		{
			new AssetIndexEntry("keep.ng.json", "keep.bin", "", "", ""),
		};
		var both = new[]
		{
			remaining[0],
			new AssetIndexEntry("sub/gone.ng.json", "sub/gone.bin", "", "", ""),
		};

		try
		{
			WriteFile(root, "keep.bin", "keep");
			WriteFile(root, "keep.ng.json", Sidecar(Guid.NewGuid()));
			WriteFile(root, "sub/gone.bin", "gone");
			WriteFile(root, "sub/gone.ng.json", Sidecar(Guid.NewGuid()));

			new AssetIndexer().Index(root, output, both);

			// Act
			new AssetIndexer().Index(root, output, remaining);

			// Assert
			File.Exists(Path.Combine(output, "sub/gone.bin")).Should().BeFalse();
			File.Exists(Path.Combine(output, "sub/gone.ng.json")).Should().BeFalse();
			Directory.Exists(Path.Combine(output, "sub")).Should().BeFalse();

			using var manifest = ReadManifest(output);
			manifest.RootElement.GetProperty("assets").GetArrayLength().Should().Be(1);
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_DuplicateId_ThrowsNamingBothSources()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");
		var id = Guid.NewGuid();

		try
		{
			WriteFile(root, "a.ng.json", Sidecar(id));
			WriteFile(root, "b.ng.json", Sidecar(id));

			var entries = new[]
			{
				new AssetIndexEntry("a.ng.json", "", "", "", ""),
				new AssetIndexEntry("b.ng.json", "", "", "", ""),
			};

			// Act
			var act = () => new AssetIndexer().Index(root, output, entries);

			// Assert
			act.Should()
				.Throw<InvalidOperationException>()
				.WithMessage("*a.ng.json*b.ng.json*");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_DuplicateTargetPath_Throws()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");

		try
		{
			WriteFile(root, "a.ng.json", Sidecar(Guid.NewGuid()));
			WriteFile(root, "b.ng.json", Sidecar(Guid.NewGuid()));

			var entries = new[]
			{
				new AssetIndexEntry("a.ng.json", "", "", "same.ng.json", ""),
				new AssetIndexEntry("b.ng.json", "", "", "same.ng.json", ""),
			};

			// Act
			var act = () => new AssetIndexer().Index(root, output, entries);

			// Assert
			act.Should()
				.Throw<InvalidOperationException>()
				.WithMessage("*same.ng.json*");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_PackPathEscapingRoot_Throws()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");

		try
		{
			WriteFile(root, "a.ng.json", Sidecar(Guid.NewGuid()));
			WriteFile(root, "a.bin", "a");

			var entries = new[]
			{
				new AssetIndexEntry("a.ng.json", "a.bin", "", "", "../outside.bin"),
			};

			// Act
			var act = () => new AssetIndexer().Index(root, output, entries);

			// Assert
			act.Should()
				.Throw<InvalidOperationException>()
				.WithMessage("*must stay inside*");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_ManifestNameCollision_Throws()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");

		try
		{
			WriteFile(root, "a.ng.json", Sidecar(Guid.NewGuid()));

			var entries = new[]
			{
				new AssetIndexEntry(
					"a.ng.json",
					"",
					"",
					AssetIndexer.ManifestFileName,
					""
				),
			};

			// Act
			var act = () => new AssetIndexer().Index(root, output, entries);

			// Assert
			act.Should().Throw<InvalidOperationException>();
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void Index_EmptyList_WritesEmptyManifest()
	{
		// Arrange
		var root = CreateRoot();
		var output = Path.Combine(root, "obj", "pack");

		try
		{
			// Act
			new AssetIndexer().Index(root, output, []);

			// Assert
			using var manifest = ReadManifest(output);
			manifest.RootElement.GetProperty("assets").GetArrayLength().Should().Be(0);
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}


	[Fact]
	public void ReadFromFile_ParsesFiveFields()
	{
		// Arrange
		var path = Path.Combine(Path.GetTempPath(), $"ngame-assets-{Guid.NewGuid():N}.txt");

		try
		{
			File.WriteAllLines(
				path,
				[
					"a.ng.json|a.bin|obj/a.bin|link/a.ng.json|link/a.bin",
					"b.ng.json||||",
				]
			);

			// Act
			var entries = AssetIndexEntryList.ReadFromFile(path);

			// Assert
			entries.Should().Equal(
				new AssetIndexEntry("a.ng.json", "a.bin", "obj/a.bin", "link/a.ng.json", "link/a.bin"),
				new AssetIndexEntry("b.ng.json", "", "", "", "")
			);
		}
		finally
		{
			File.Delete(path);
		}
	}


	[Fact]
	public void ReadFromFile_WrongFieldCount_Throws()
	{
		// Arrange
		var path = Path.Combine(Path.GetTempPath(), $"ngame-assets-{Guid.NewGuid():N}.txt");

		try
		{
			File.WriteAllLines(path, ["a.ng.json|a.bin"]);

			// Act
			var act = () => AssetIndexEntryList.ReadFromFile(path);

			// Assert
			act.Should()
				.Throw<InvalidOperationException>()
				.WithMessage("*line 1*expected 5*");
		}
		finally
		{
			File.Delete(path);
		}
	}


	private static string CreateRoot()
	{
		var root = Path.Combine(Path.GetTempPath(), $"ngame-index-{Guid.NewGuid():N}");
		Directory.CreateDirectory(root);
		return root;
	}


	private static void WriteFile(string root, string relativePath, string content)
	{
		var path = Path.Combine(root, relativePath);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path, content);
	}


	private static string Sidecar(Guid id) => $$"""{ "Id": "{{id}}" }""";


	private static JsonDocument ReadManifest(string output) =>
		JsonDocument.Parse(
			File.ReadAllText(Path.Combine(output, AssetIndexer.ManifestFileName))
		);
}
