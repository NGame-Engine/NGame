using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Contracts.Tests.Engine.Ecs;



public class ComponentAttributeTests
{
	[Fact]
	public void GetName_ImplicitComponent_ReturnsTypeName()
	{
		// Act
		var name = ComponentAttribute.GetName(typeof(ImplicitComponent));

		// Assert
		name.Should().Be("ImplicitComponent");
	}


	[Fact]
	public void GetName_ExplicitComponent_ReturnsExplicitValue()
	{
		// Act
		var name = ComponentAttribute.GetName(typeof(ExplicitComponent));

		// Assert
		name.Should().Be("Abc");
	}


	[Fact]
	public void GetDiscriminator_ImplicitComponent_ReturnsFullType()
	{
		// Act
		var discriminator = ComponentAttribute.GetDiscriminator(typeof(ImplicitComponent));

		// Assert
		discriminator
			.Should()
			.Be("NGame.Contracts.Tests.Engine.Ecs.ComponentAttributeTests+ImplicitComponent");
	}


	[Fact]
	public void GetDiscriminator_ExplicitComponent_ReturnsExplicitValue()
	{
		// Act
		var discriminator = ComponentAttribute.GetDiscriminator(typeof(ExplicitComponent));

		// Assert
		discriminator.Should().Be("Def");
	}



	[Component]
	private class ImplicitComponent;



	[Component(Name = "Abc", Discriminator = "Def")]
	private class ExplicitComponent;
}
