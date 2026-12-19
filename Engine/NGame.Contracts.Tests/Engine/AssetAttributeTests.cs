using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Contracts.Tests.Engine;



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
		var discriminator = AssetAttribute.GetDiscriminator(typeof(ImplicitAsset));

		// Assert
		discriminator
			.Should()
			.Be("NGame.Contracts.Tests.Engine.AssetAttributeTests+ImplicitAsset");
	}


	[Fact]
	public void GetDiscriminator_ExplicitAsset_ReturnsExplicitValue()
	{
		// Act
		var discriminator = AssetAttribute.GetDiscriminator(typeof(ExplicitAsset));

		// Assert
		discriminator.Should().Be("Def");
	}



	[Asset]
	private class ImplicitAsset;



	[Asset(Name = "Abc", Discriminator = "Def")]
	private class ExplicitAsset;
}
