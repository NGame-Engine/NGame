using AwesomeAssertions;
using NGame.Ecs.ChangeBuffers;

namespace NGame.Engine.Tests.Ecs.ChangeBuffers;



public class ComponentSetTests
{
	[Fact]
	public void Components_ReturnsConstructorDictionary()
	{
		// Arrange
		var dictionary = new Dictionary<Type, object>();
		var componentSet = new ComponentSet(dictionary);

		// Act
		var result = componentSet.Components;

		// Assert
		result.Should().BeSameAs(dictionary);
	}


	[Fact]
	public void AddComponent_AddsComponentToDictionary()
	{
		// Arrange
		var componentSet = new ComponentSet(new Dictionary<Type, object>());

		// Act
		componentSet.AddComponent(42);

		// Assert
		componentSet.Components.Should().ContainKey(typeof(int));
		componentSet.Components[typeof(int)].Should().Be(42);
	}


	[Fact]
	public void AddComponent_OverwritesExistingComponentOfType()
	{
		// Arrange
		var componentSet = new ComponentSet(new Dictionary<Type, object>
		{
			{ typeof(int), 42 }
		});

		// Act
		componentSet.AddComponent(99);

		// Assert
		componentSet.Components[typeof(int)].Should().Be(99);
	}


	[Fact]
	public void AddComponents_AddsAllComponentsToDictionary()
	{
		// Arrange
		var componentSet = new ComponentSet(new Dictionary<Type, object>());
		var components = new object[] { 42, "test", true };

		// Act
		componentSet.AddComponents(components);

		// Assert
		componentSet.Components[typeof(int)].Should().Be(42);
		componentSet.Components[typeof(string)].Should().Be("test");
		componentSet.Components[typeof(bool)].Should().Be(true);
	}


	[Fact]
	public void AddComponents_OverwritesExistingComponents()
	{
		// Arrange
		var componentSet = new ComponentSet(new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "old" }
		});
		var newComponents = new object[] { 100, "updated" };

		// Act
		componentSet.AddComponents(newComponents);

		// Assert
		componentSet.Components[typeof(int)].Should().Be(100);
		componentSet.Components[typeof(string)].Should().Be("updated");
	}


	[Fact]
	public void TryGetComponent_ComponentExists_ReturnsTrueAndComponent()
	{
		// Arrange
		var componentSet = new ComponentSet(new Dictionary<Type, object>
		{
			{ typeof(int), 42 }
		});

		// Act
		var result = componentSet.TryGetComponent(out int component);

		// Assert
		result.Should().BeTrue();
		component.Should().Be(42);
	}


	[Fact]
	public void TryGetComponent_ComponentDoesNotExist_ReturnsFalseAndDefault()
	{
		// Arrange
		var componentSet = new ComponentSet(new Dictionary<Type, object>());

		// Act
		var result = componentSet.TryGetComponent(out int component);

		// Assert
		result.Should().BeFalse();
		component.Should().Be(0);
	}


	[Fact]
	public void TryGetComponent_ReferenceTypeDoesNotExist_ReturnsFalseAndNull()
	{
		// Arrange
		var componentSet = new ComponentSet(new Dictionary<Type, object>());

		// Act
		var result = componentSet.TryGetComponent(out string? component);

		// Assert
		result.Should().BeFalse();
		component.Should().BeNull();
	}
}
