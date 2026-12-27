using AwesomeAssertions;
using NGame.Engine;
using NGame.Plugin.Font;

namespace NGame.Plugin.Font.Tests;



public class FontAssetDataExtensionsTests
{
	[Fact]
	public void FontDeclaresItsDataExtensions()
	{
		AssetAttribute
			.GetDataExtensions(typeof(Font))
			.Should()
			.Equal([".otf", ".ttf"]);
	}
}
