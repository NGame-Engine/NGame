using AwesomeAssertions;
using NGame.Editor;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Palettes;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Tests.Palettes;



public class PaletteIndexTests
{
	private static readonly ProjectTypes Types = ProjectTypeScanner.Scan(
		[typeof(Palette).Assembly]
	);

	private static readonly Guid PaletteId =
		Guid.Parse("6f83d6a0-56fb-4b70-a55c-78e456bc7281");


	[Fact]
	public void ReadsColorsFromPaletteAssets()
	{
		using var project = new TempProject();
		project.Write("Sunset.ng.json", $$"""
			{
				"$asset": "NGame.Engine.Palette",
				"Id": "{{PaletteId}}",
				"Colors": ["#DC143CFF", "#112233"]
			}
			""");
		using var assets = new AssetFileIndex(project.Root);
		assets.Start();
		using var palettes = new PaletteIndex(assets, Types, TestEngine.JsonOptions);

		var palette = palettes.Palettes.Should().ContainSingle().Subject;

		palette.Name.Should().Be("Sunset");
		palette.Colors.Should().Equal(
			new EditorColor(220, 20, 60, 255),
			new EditorColor(0x11, 0x22, 0x33, 255)
		);
	}


	[Fact]
	public void SkipsUnreadablePalettes()
	{
		using var project = new TempProject();
		project.Write("Broken.ng.json", $$"""
			{
				"$asset": "NGame.Engine.Palette",
				"Id": "{{PaletteId}}",
				"Colors": ["not-a-color"]
			}
			""");
		using var assets = new AssetFileIndex(project.Root);
		assets.Start();
		using var palettes = new PaletteIndex(assets, Types, TestEngine.JsonOptions);

		palettes.Palettes.Should().BeEmpty();
	}


	[Fact]
	public void RefreshesWhenTheAssetIndexChanges()
	{
		using var project = new TempProject();
		using var assets = new AssetFileIndex(project.Root);
		assets.Start();
		using var palettes = new PaletteIndex(assets, Types, TestEngine.JsonOptions);
		palettes.Palettes.Should().BeEmpty();

		project.Write("New.ng.json", $$"""
			{
				"$asset": "NGame.Engine.Palette",
				"Id": "{{PaletteId}}",
				"Colors": ["#00000000"]
			}
			""");
		palettes.Palettes.Should().BeEmpty();

		assets.Refresh();

		palettes.Palettes.Should().ContainSingle().Subject.Colors
			.Should().Equal(new EditorColor(0, 0, 0, 0));
	}
}
