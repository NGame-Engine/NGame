using AwesomeAssertions;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class ComponentTypeRegistryTests
{
	[Fact]
	public void CreateArray_UsesRegisteredFactory()
	{
		// Arrange
		var registry = new ComponentTypeRegistry();
		registry.Add(typeof(ProbeComponent), size => new ProbeComponent[size]);

		// Act
		var array = registry.CreateArray(typeof(ProbeComponent), 4);

		// Assert
		array.Should().BeOfType<ProbeComponent[]>().Which.Should().HaveCount(4);
	}


	[Fact]
	public void CreateArray_UnregisteredType_CreatesArrayOfThatType()
	{
		// Arrange
		var registry = new ComponentTypeRegistry();

		// Act
		var array = registry.CreateArray(typeof(ProbeComponent), 3);

		// Assert
		array.Should().BeOfType<ProbeComponent[]>().Which.Should().HaveCount(3);
	}



	public struct ProbeComponent
	{
		public int Value { get; set; }
	}
}
