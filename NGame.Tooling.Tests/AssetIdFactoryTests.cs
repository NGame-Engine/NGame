using AwesomeAssertions;

namespace NGame.Tooling.Tests;



public class AssetIdFactoryTests
{
	[Fact]
	public void Create_SamePackAndPath_ReturnsSameId()
	{
		// Act
		var first = AssetIdFactory.Create("Game", "Sprites/hero.png.ng.json");
		var second = AssetIdFactory.Create("Game", "Sprites/hero.png.ng.json");

		// Assert
		first.Should().Be(second);
	}


	[Fact]
	public void Create_PathSeparatorsAreInterchangeable()
	{
		// Act
		var windowsPath = AssetIdFactory.Create("Game", @"Sprites\hero.png.ng.json");
		var unixPath = AssetIdFactory.Create("Game", "Sprites/hero.png.ng.json");

		// Assert
		windowsPath.Should().Be(unixPath);
	}


	[Fact]
	public void Create_DifferentPath_ReturnsDifferentId()
	{
		// Act
		var first = AssetIdFactory.Create("Game", "Sprites/hero.png.ng.json");
		var second = AssetIdFactory.Create("Game", "Sprites/villain.png.ng.json");

		// Assert
		first.Should().NotBe(second);
	}


	[Fact]
	public void Create_DifferentPack_ReturnsDifferentId()
	{
		// Act
		var first = AssetIdFactory.Create("First", "Sprites/hero.png.ng.json");
		var second = AssetIdFactory.Create("Second", "Sprites/hero.png.ng.json");

		// Assert
		first.Should().NotBe(second);
	}
}
