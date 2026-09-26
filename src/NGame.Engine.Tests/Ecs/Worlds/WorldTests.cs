using AwesomeAssertions;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;
using NSubstitute;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class WorldTests
{
	[Fact]
	public void Constructor_ShouldInitializeCorrectly()
	{
		// Arrange
		var componentEventInvoker = Substitute.For<IComponentEventInvoker>();

		// Act
		var world = new World(componentEventInvoker);

		// Assert
		world.Should().NotBeNull();
	}


	[Fact]
	public void AddNewEntity_ShouldAddEntityToWorld()
	{
		// Arrange
		var componentEventInvoker = Substitute.For<IComponentEventInvoker>();
		var world = new World(componentEventInvoker);

		var entity = new Entity();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Test" }
		};

		// Act
		world.AddNewEntity(entity, components);

		// Assert
		componentEventInvoker.Received(1).InvokeAdded(entity, typeof(int), 42);
		componentEventInvoker.Received(1).InvokeAdded(entity, typeof(string), "Test");

		var componentSet = world.GetComponents(entity);
		componentSet!.TryGetComponent(out int optionalInt);
		optionalInt.Should().Be(42);

		componentSet.TryGetComponent(out string optionalString);
		optionalString.Should().Be("Test");
	}


	[Fact]
	public void AddNewComponent_ShouldAddComponentToExistingEntity()
	{
		// Arrange
		var componentEventInvoker = Substitute.For<IComponentEventInvoker>();
		var world = new World(componentEventInvoker);

		var entity = new Entity();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 }
		};
		world.AddNewEntity(entity, components);

		// Act
		world.AddNewComponent(entity, typeof(string), "NewComponent");

		// Assert
		componentEventInvoker.Received(1)
			.InvokeAdded(entity, typeof(string), "NewComponent");

		var componentSet = world.GetComponents(entity);
		componentSet!.TryGetComponent(out string optionalString);
		optionalString.Should().Be("NewComponent");
	}


	[Fact]
	public void UpdateComponent_ShouldUpdateExistingComponent()
	{
		// Arrange
		var componentEventInvoker = Substitute.For<IComponentEventInvoker>();
		var world = new World(componentEventInvoker);

		var entity = new Entity();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 }
		};
		world.AddNewEntity(entity, components);

		// Act
		world.UpdateComponent(entity, 99);

		// Assert
		var componentSet = world.GetComponents(entity);
		componentSet!.TryGetComponent(out int updatedComponent);
		updatedComponent.Should().Be(99);
	}


	[Fact]
	public void DestroyComponent_ShouldRemoveSpecificComponent()
	{
		// Arrange
		var componentEventInvoker = Substitute.For<IComponentEventInvoker>();
		var world = new World(componentEventInvoker);

		var entity = new Entity();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Test" }
		};
		world.AddNewEntity(entity, components);

		// Act
		world.DestroyComponent(entity, typeof(int));

		// Assert
		componentEventInvoker.Received(1).InvokeRemoving(entity, typeof(int), 42);

		var componentSet = world.GetComponents(entity);
		var hasInt = componentSet!.TryGetComponent(out int _);
		hasInt.Should().Be(false);

		componentSet.TryGetComponent(out string optionalString);
		optionalString.Should().Be("Test"); // Other components are untouched
	}


	[Fact]
	public void DestroyKey_ShouldRemoveEntityAndAllComponents()
	{
		// Arrange
		var componentEventInvoker = Substitute.For<IComponentEventInvoker>();
		var world = new World(componentEventInvoker);

		var entity = new Entity();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Test" }
		};
		world.AddNewEntity(entity, components);

		// Act
		world.DestroyKey(entity);

		// Assert
		componentEventInvoker.Received(1).InvokeRemoving(entity, typeof(int), 42);
		componentEventInvoker.Received(1).InvokeRemoving(entity, typeof(string), "Test");

		var componentSet = world.GetComponents(entity);
		componentSet.Should().Be(null);
	}


	[Fact]
	public void GetFittingChunkLists_ShouldReturnMatchingChunkLists()
	{
		// Arrange
		var componentEventInvoker = Substitute.For<IComponentEventInvoker>();
		var world = new World(componentEventInvoker);

		var entity1 = new Entity();
		world.AddNewEntity(
			entity1,
			new Dictionary<Type, object>
			{
				{ typeof(int), 42 },
				{ typeof(string), "Test" }
			}
		);

		var entity2 = new Entity();
		world.AddNewEntity(
			entity2,
			new Dictionary<Type, object>
			{
				{ typeof(int), 42 }
			}
		);


		// Act
		var fittingChunkLists = world.GetFittingChunkLists([typeof(int)]);


		// Assert
		var entities = fittingChunkLists
			.SelectMany(x => x.ChunkSpan.ToArray())
			.SelectMany(x => x.GetKeySpan().ToArray())
			.ToArray();

		entities.Should().Contain(entity1);
		entities.Should().Contain(entity2);
	}
}
