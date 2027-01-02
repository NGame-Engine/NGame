using AwesomeAssertions;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;
using NSubstitute;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class WorldTests
{
	private static World CreateWorld(IComponentEventHub? componentEventHub = null)
	{
		componentEventHub ??= Substitute.For<IComponentEventHub>();

		return new World(
			componentEventHub,
			new TypeSetComparer(),
			new TypeFullNameComparer(),
			new ComponentTypeRegistry()
		);
	}


	[Fact]
	public void Constructor_ShouldInitializeCorrectly()
	{
		// Act
		var world = CreateWorld();

		// Assert
		world.Should().NotBeNull();
	}


	[Fact]
	public void AddNewEntity_ShouldAddEntityToWorld()
	{
		// Arrange
		var componentEventHub = Substitute.For<IComponentEventHub>();
		var world = CreateWorld(componentEventHub);

		var entity = Guid.NewGuid();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Test" },
		};

		// Act
		world.AddNewEntity(entity, components);

		// Assert
		componentEventHub.Received(1).NotifyAdded(entity, typeof(int), 42);
		componentEventHub.Received(1).NotifyAdded(entity, typeof(string), "Test");

		world.TryGetComponent(entity, out int optionalInt);
		optionalInt.Should().Be(42);

		world.TryGetComponent(entity, out string optionalString);
		optionalString.Should().Be("Test");
	}


	[Fact]
	public void AddNewEntity_AfterLastEntityOfArchetypeDestroyed_ReusesArchetype()
	{
		// Arrange
		var world = CreateWorld();
		var firstEntity = Guid.NewGuid();
		world.AddNewEntity(
			firstEntity,
			new Dictionary<Type, object> { { typeof(int), 42 } }
		);
		world.DestroyEntity(firstEntity);

		var secondEntity = Guid.NewGuid();

		// Act
		Action act = () => world.AddNewEntity(
			secondEntity,
			new Dictionary<Type, object> { { typeof(int), 7 } }
		);

		// Assert
		act.Should().NotThrow();
		world.TryGetComponent(secondEntity, out int value).Should().BeTrue();
		value.Should().Be(7);
	}


	[Fact]
	public void AddNewComponent_ShouldAddComponentToExistingEntity()
	{
		// Arrange
		var componentEventHub = Substitute.For<IComponentEventHub>();
		var world = CreateWorld(componentEventHub);

		var entity = Guid.NewGuid();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
		};
		world.AddNewEntity(entity, components);

		// Act
		world.AddNewComponents(
			entity,
			new Dictionary<Type, object> { { typeof(string), "NewComponent" } }
		);

		// Assert
		componentEventHub.Received(1)
			.NotifyAdded(entity, typeof(string), "NewComponent");

		world.TryGetComponent(entity, out string optionalString);
		optionalString.Should().Be("NewComponent");
	}


	[Fact]
	public void UpdateComponent_ShouldUpdateExistingComponent()
	{
		// Arrange
		var componentEventHub = Substitute.For<IComponentEventHub>();
		var world = CreateWorld(componentEventHub);

		var entity = Guid.NewGuid();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
		};
		world.AddNewEntity(entity, components);

		// Act
		world.UpdateComponent(entity, 99);

		// Assert
		world.TryGetComponent(entity, out int updatedComponent);
		updatedComponent.Should().Be(99);
	}


	[Fact]
	public void DestroyComponent_ShouldRemoveSpecificComponent()
	{
		// Arrange
		var componentEventHub = Substitute.For<IComponentEventHub>();
		var world = CreateWorld(componentEventHub);

		var entity = Guid.NewGuid();
		var components = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Test" },
		};
		world.AddNewEntity(entity, components);

		// Act
		world.DestroyComponent(entity, typeof(int));

		// Assert
		componentEventHub.Received(1).NotifyRemoving(entity, typeof(int), 42);

		var hasInt = world.TryGetComponent(entity, out int _);
		hasInt.Should().Be(false);

		world.TryGetComponent(entity, out string optionalString);
		optionalString.Should().Be("Test"); // Other components are untouched
	}


	[Fact]
	public void GetFittingChunkLists_ShouldReturnMatchingChunkLists()
	{
		// Arrange
		var world = CreateWorld();

		var entity1 = Guid.NewGuid();
		world.AddNewEntity(
			entity1,
			new Dictionary<Type, object>
			{
				{ typeof(int), 42 },
				{ typeof(string), "Test" },
			}
		);

		var entity2 = Guid.NewGuid();
		world.AddNewEntity(
			entity2,
			new Dictionary<Type, object>
			{
				{ typeof(int), 42 },
			}
		);


		// Act
		var fittingChunkLists = new List<ChunkList>();
		world.AddFittingChunkLists([typeof(int)], fittingChunkLists);


		// Assert
		var entities = fittingChunkLists
			.SelectMany(x => x.ChunkSpan.ToArray())
			.SelectMany(x => x.GetKeySpan().ToArray())
			.ToArray();

		entities.Should().Contain(entity1);
		entities.Should().Contain(entity2);
	}
}
