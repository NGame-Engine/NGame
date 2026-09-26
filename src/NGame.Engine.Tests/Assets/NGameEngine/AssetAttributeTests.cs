using AwesomeAssertions;

namespace NGame.Engine.Tests.Assets.NGameEngine;



public class AssetAttributeTests
{
	[Fact]
	public void GetName_ImplicitAsset_ReturnsTypeName()
	{
		// Act
		var name = AssetAttribute.GetName(typeof(ImplicitAsset));

		// Assert
		name.Should().Be("ImplicitAsset");
	}


	[Fact]
	public void GetName_ExplicitAsset_ReturnsExplicitValue()
	{
		// Act
		var name = AssetAttribute.GetName(typeof(ExplicitAsset));

		// Assert
		name.Should().Be("Abc");
	}


	[Fact]
	public void GetDiscriminator_ImplicitAsset_ReturnsFullType()
	{
		// Act
		var name = AssetAttribute.GetDiscriminator(typeof(ImplicitAsset));

		// Assert
		name.Should().Be(
			"NGame.Engine.Tests.Assets.NGameEngine.AssetAttributeTests+ImplicitAsset"
		);
	}


	[Fact]
	public void GetDiscriminator_ExplicitAsset_ReturnsExplicitValue()
	{
		// Act
		var name = AssetAttribute.GetDiscriminator(typeof(ExplicitAsset));

		// Assert
		name.Should().Be("Def");
	}



	[Asset]
	private class ImplicitAsset;



	[Asset(Name = "Abc", Discriminator = "Def")]
	private class ExplicitAsset;
}
