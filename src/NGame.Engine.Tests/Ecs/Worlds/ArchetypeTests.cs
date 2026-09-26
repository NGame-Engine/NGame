using AwesomeAssertions;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class ArchetypeTests
{
	[Fact]
	public void Constructor_ShouldInitializeTypeIndicesCorrectly()
	{
		// Arrange
		var types = new HashSet<Type> { typeof(int), typeof(string), typeof(DateTime) };

		// Act
		var archetype = new Archetype(types);

		// Assert
		archetype.TypeIndices.Should().HaveCount(types.Count);
		archetype.TypeIndices[typeof(int)].Should().Be(0);
		archetype.TypeIndices[typeof(string)].Should().Be(1);
		archetype.TypeIndices[typeof(DateTime)].Should().Be(2);
	}


	[Fact]
	public void Constructor_ShouldInitializeComponentTypesCorrectly()
	{
		// Arrange
		var types = new HashSet<Type> { typeof(int), typeof(string), typeof(DateTime) };

		// Act
		var archetype = new Archetype(types);

		// Assert
		archetype.ComponentTypes.Should().BeEquivalentTo(types);
	}


	[Fact]
	public void HasOnlyComponents_ShouldReturnTrue_WhenOnlyExactComponentsExist()
	{
		// Arrange
		var types = new HashSet<Type> { typeof(int), typeof(string), typeof(DateTime) };
		var archetype = new Archetype(types);

		// Act
		var result = archetype.HasOnlyComponents(
		[typeof(int), typeof(string), typeof(DateTime)]);

		// Assert
		result.Should().BeTrue();
	}


	[Fact]
	public void HasOnlyComponents_ShouldReturnFalse_WhenAdditionalComponentsExist()
	{
		// Arrange
		var types = new HashSet<Type> { typeof(int), typeof(string) };
		var archetype = new Archetype(types);

		// Act
		var result = archetype.HasOnlyComponents(new[] { typeof(int) });

		// Assert
		result.Should().BeFalse();
	}


	[Fact]
	public void HasComponents_ShouldReturnTrue_WhenAllComponentsAreContained()
	{
		// Arrange
		var types = new HashSet<Type> { typeof(int), typeof(string), typeof(DateTime) };
		var archetype = new Archetype(types);

		// Act
		var result = archetype.HasComponents(new[] { typeof(int), typeof(string) });

		// Assert
		result.Should().BeTrue();
	}


	[Fact]
	public void HasComponents_ShouldReturnFalse_WhenNotAllComponentsAreContained()
	{
		// Arrange
		var types = new HashSet<Type> { typeof(int), typeof(string) };
		var archetype = new Archetype(types);

		// Act
		var result = archetype.HasComponents(new[] { typeof(DateTime) });

		// Assert
		result.Should().BeFalse();
	}


	[Fact]
	public void HasComponents_ShouldReturnTrue_WhenCheckingWithEmptySet()
	{
		// Arrange
		var types = new HashSet<Type> { typeof(int), typeof(string) };
		var archetype = new Archetype(types);

		// Act
		var result = archetype.HasComponents(Array.Empty<Type>());

		// Assert
		result.Should().BeTrue();
	}
}
