using AwesomeAssertions;
using NGame.Ecs;
using NGame.Ecs.ChangeBuffers;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.NGameEngine;



public class EcsImplementationTests
{
	[Fact]
	public void IsAlive_AliveEntity_ReturnsTrue()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act / Assert
		ecs.IsAlive(entity).Should().BeTrue();
	}


	[Fact]
	public void IsAlive_DestroyedEntity_ReturnsFalse()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });
		world.DestroyEntity(entity);

		// Act / Assert
		ecs.IsAlive(entity).Should().BeFalse();
	}


	[Fact]
	public void IsAlive_PendingCreateEntity_ReturnsTrue()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var builder = ecs.AddEntity("Pending");

		// Act / Assert
		ecs.IsAlive(builder.EntityId).Should().BeTrue();
	}


	[Fact]
	public void GetOptionalComponent_PendingUpdate_ReturnsUpdatedValue()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });
		ecs.UpdateExistingComponent(entity, 99);

		// Act / Assert
		ecs.GetOptionalComponent<int>(entity).Should().Be(99);
	}


	[Fact]
	public void GetOptionalComponent_AddThenUpdate_ReturnsUpdatedValue()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var entity = Guid.NewGuid();
		ecs.AddNewComponent(entity, 42);
		ecs.UpdateExistingComponent(entity, 99);

		// Act / Assert
		ecs.GetOptionalComponent<int>(entity).Should().Be(99);
	}


	[Fact]
	public void GetOptionalComponent_PendingAdd_ReturnsAddedValue()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var entity = Guid.NewGuid();
		ecs.AddNewComponent(entity, 42);

		// Act / Assert
		ecs.GetOptionalComponent<int>(entity).Should().Be(42);
	}


	[Fact]
	public void GetOptionalComponent_WorldValue_ReturnsWorldValue()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act / Assert
		ecs.GetOptionalComponent<int>(entity).Should().Be(42);
	}


	[Fact]
	public void GetOptionalComponent_MissingEntity_ThrowsDescriptiveException()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = new ChangeBuffer(world, new EntityNameRegistry());
		var queryExecutor = new QueryExecutor(world);
		IEcs ecs = new EcsImplementation(world, changeBuffer, queryExecutor);
		var entity = Guid.NewGuid();

		// Act
		Action act = () => ecs.GetOptionalComponent<int>(entity);

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	private static World CreateWorld() =>
		new(
			new ComponentEventHub(),
			new TypeSetComparer(),
			new TypeFullNameComparer(),
			new ComponentTypeRegistry()
		);
}
