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


	[Fact]
	public void GetDataExtensions_NoDeclarations_ReturnsEmpty()
	{
		var extensions = AssetAttribute.GetDataExtensions(typeof(ImplicitAsset));

		extensions.Should().BeEmpty();
	}


	[Fact]
	public void GetDataExtensions_NormalizesDeclaredExtensions()
	{
		var extensions = AssetAttribute.GetDataExtensions(typeof(AssetWithExtensions));

		extensions.Should().Equal(".png", ".wav", ".ttf");
	}


	[Fact]
	public void GetDataExtensions_InvalidDeclaration_Throws()
	{
		var act = () => AssetAttribute.GetDataExtensions(typeof(AssetWithInvalidExtension));

		act.Should().Throw<ArgumentException>();
	}



	[Asset]
	private class ImplicitAsset;



	[Asset(Name = "Abc", Discriminator = "Def")]
	private class ExplicitAsset;



	[Asset(DataExtensions = [" PNG ", "wav", ".TTF"])]
	private class AssetWithExtensions;



	[Asset(DataExtensions = ["*.png"])]
	private class AssetWithInvalidExtension;
}
