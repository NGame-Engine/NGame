using AwesomeAssertions;
using NGame.Ecs;
using NGame.Ecs.ChangeBuffers;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.ChangeBuffers;



public class ChangeBufferTests
{
	[Fact]
	public void AddEntity_ShouldRegisterPendingChangeSet()
	{
		// Arrange
		var changeBuffer = CreateChangeBuffer();

		// Act
		var entity = changeBuffer.AddEntity("").EntityId;

		// Assert
		var changeSet = changeBuffer.GetOptionalChangeSet(entity);
		changeSet.Should().NotBeNull();
		changeSet.IsNew.Should().BeTrue();
	}


	[Fact]
	public void GetOptionalChangeSet_EntityWithoutPendingChanges_ShouldReturnNull()
	{
		// Arrange
		var changeBuffer = CreateChangeBuffer();

		// Act
		var changeSet = changeBuffer.GetOptionalChangeSet(Guid.NewGuid());

		// Assert
		changeSet.Should().BeNull();
	}


	[Fact]
	public void MultipleOperations_SameEntity_ShouldAccumulateIntoOneChangeSet()
	{
		// Arrange
		var changeBuffer = CreateChangeBuffer();
		var entity = changeBuffer.AddEntity("").EntityId;
		var originalChangeSet = changeBuffer.GetOptionalChangeSet(entity);

		// Act
		changeBuffer.AddNewComponent(entity, 42);
		changeBuffer.UpdateComponent(entity, "updated");
		changeBuffer.DestroyComponent<int>(entity);

		// Assert
		var changeSet = changeBuffer.GetOptionalChangeSet(entity);
		changeSet.Should().BeSameAs(originalChangeSet);
		changeSet.ComponentsToAdd.Should().ContainKey(typeof(int));
		changeSet.ComponentsToAdd.Should().ContainKey(typeof(string));
		changeSet.ComponentsToAdd[typeof(string)].Should().Be("updated");
		changeSet.ComponentsToDestroy.Should().Contain(typeof(int));
	}


	[Fact]
	public void AddNewComponent_DuplicatePendingAdd_ThrowsDescriptiveException()
	{
		// Arrange
		var changeBuffer = CreateChangeBuffer();
		var entity = changeBuffer.AddEntity("").EntityId;
		changeBuffer.AddNewComponent(entity, 42);

		// Act
		Action act = () => changeBuffer.AddNewComponent(entity, 99);

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void ApplyChanges_ShouldTransferEntityToWorldAndClearPendingChangeSet()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = CreateChangeBuffer(world);
		var entity = changeBuffer.AddEntity("").EntityId;
		changeBuffer.AddNewComponent(entity, 42);

		// Act
		changeBuffer.ApplyChanges();

		// Assert
		changeBuffer.GetOptionalChangeSet(entity).Should().BeNull();

		var exists = world.TryGetComponent(entity, out int component);
		exists.Should().BeTrue();
		component.Should().Be(42);
	}


	[Fact]
	public void ApplyChanges_ExistingEntityWithMultipleAdds_AppliesAllInOneMove()
	{
		// Arrange
		var world = CreateWorld();
		var changeBuffer = CreateChangeBuffer(world);
		var entity = changeBuffer.AddEntity("").EntityId;
		changeBuffer.AddNewComponent(entity, 42);
		changeBuffer.ApplyChanges();

		changeBuffer.AddNewComponent(entity, "New");
		changeBuffer.AddNewComponent(entity, true);

		// Act
		changeBuffer.ApplyChanges();

		// Assert
		world.TryGetComponent<int>(entity, out var intValue);
		intValue.Should().Be(42);
		world.TryGetComponent<string>(entity, out var stringValue);
		stringValue.Should().Be("New");
		world.TryGetComponent<bool>(entity, out var boolValue);
		boolValue.Should().BeTrue();
	}


	[Fact]
	public void AddEntity_RegistersEntityName()
	{
		// Arrange
		var entityNames = new EntityNameRegistry();
		var changeBuffer = new ChangeBuffer(CreateWorld(), entityNames);

		// Act
		var builder = changeBuffer.AddEntity("Named");

		// Assert
		entityNames.GetName(builder.EntityId).Should().Be("Named");
	}


	[Fact]
	public void ApplyChanges_DestroyEntity_RemovesEntityName()
	{
		// Arrange
		var entityNames = new EntityNameRegistry();
		var changeBuffer = new ChangeBuffer(CreateWorld(), entityNames);
		var builder = changeBuffer.AddEntity("Named");

		// Act
		changeBuffer.DestroyEntity(builder.EntityId);
		changeBuffer.ApplyChanges();

		// Assert
		entityNames.GetName(builder.EntityId).Should().BeNull();
	}


	private static ChangeBuffer CreateChangeBuffer(World? world = null)
	{
		world ??= CreateWorld();
		return new ChangeBuffer(world, new EntityNameRegistry());
	}


	private static World CreateWorld() =>
		new(
			new ComponentEventHub(),
			new TypeSetComparer(),
			new TypeFullNameComparer(),
			new ComponentTypeRegistry()
		);
}
