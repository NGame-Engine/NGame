using AwesomeAssertions;
using NGame.Engine;
using NGame.Plugin.MyraUI;

namespace NGame.Plugin.MyraUI.Tests;



public class GuiDefinitionAssetDataExtensionsTests
{
	[Fact]
	public void GuiDefinitionDeclaresItsDataExtensions()
	{
		AssetAttribute
			.GetDataExtensions(typeof(GuiDefinition))
			.Should()
			.Equal([".xmmp"]);
	}
}
