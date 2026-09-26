using AwesomeAssertions;

namespace NGame.Engine.Tests.Ecs.NGameEngine;



public class ComponentAttributeTests
{
	[Fact]
	public void GetName_ImplicitAsset_ReturnsTypeName()
	{
		// Act
		var name = ComponentAttribute.GetName(typeof(ImplicitComponent));

		// Assert
		name.Should().Be("ImplicitComponent");
	}


	[Fact]
	public void GetName_ExplicitAsset_ReturnsExplicitValue()
	{
		// Act
		var name = ComponentAttribute.GetName(typeof(ExplicitComponent));

		// Assert
		name.Should().Be("Abc");
	}


	[Fact]
	public void GetDiscriminator_ImplicitAsset_ReturnsFullType()
	{
		// Act
		var name = ComponentAttribute.GetDiscriminator(typeof(ImplicitComponent));

		// Assert
		name.Should().Be(
			"NGame.Engine.Tests.Ecs.NGameEngine.ComponentAttributeTests+ImplicitComponent"
		);
	}


	[Fact]
	public void GetDiscriminator_ExplicitAsset_ReturnsExplicitValue()
	{
		// Act
		var name = ComponentAttribute.GetDiscriminator(typeof(ExplicitComponent));

		// Assert
		name.Should().Be("Def");
	}



	[Component]
	private class ImplicitComponent;



	[Component(Name = "Abc", Discriminator = "Def")]
	private class ExplicitComponent;
}
