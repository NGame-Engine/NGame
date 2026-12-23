using AwesomeAssertions;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class WorldComponentAccessTests
{
	private static World CreateWorld() =>
		new(
			new ComponentEventHub(),
			new TypeSetComparer(),
			new TypeFullNameComparer(),
			new ComponentTypeRegistry()
		);


	[Fact]
	public void TryGetComponent_ExistingEntityAndComponent_ReturnsTrueAndValue()
	{
		// Arrange
		var world = CreateWorld();
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Hello" },
		});

		// Act
		var foundInt = world.TryGetComponent<int>(entity, out var intValue);
		var foundString = world.TryGetComponent<string>(entity, out var stringValue);

		// Assert
		foundInt.Should().BeTrue();
		intValue.Should().Be(42);
		foundString.Should().BeTrue();
		stringValue.Should().Be("Hello");
	}


	[Fact]
	public void TryGetComponent_ComponentAbsent_ReturnsFalse()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		var found = world.TryGetComponent<string>(entity, out var value);

		// Assert
		found.Should().BeFalse();
		value.Should().BeNull();
	}


	[Fact]
	public void TryGetComponent_EntityAbsent_ReturnsFalse()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());

		// Act
		var found = world.TryGetComponent<int>(Guid.NewGuid(), out var value);

		// Assert
		found.Should().BeFalse();
		value.Should().Be(0);
	}


	[Fact]
	public void HasEntity_ReturnsPresenceCorrectly()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 1 } });

		// Act / Assert
		world.HasEntity(entity).Should().BeTrue();
		world.HasEntity(Guid.NewGuid()).Should().BeFalse();
	}


	[Fact]
	public void UpdateComponent_Generic_UpdatesValueWithoutAffectingOthers()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Old" },
		});

		// Act
		world.UpdateComponent(entity, 99);

		// Assert
		world.TryGetComponent<int>(entity, out var intValue);
		intValue.Should().Be(99);
		world.TryGetComponent<string>(entity, out var stringValue);
		stringValue.Should().Be("Old");
	}


	[Fact]
	public void UpdateComponent_StructComponent_RoundTripsByValue()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object>
		{
			{ typeof(TestStruct), new TestStruct { Value = 1 } },
		});

		// Act
		world.UpdateComponent(entity, new TestStruct { Value = 2 });

		// Assert
		world.TryGetComponent<TestStruct>(entity, out var value);
		value.Value.Should().Be(2);
	}


	[Fact]
	public void AddNewComponent_MovesEntityAndPreservesExistingComponents()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Old" },
		});

		// Act
		world.AddNewComponents(
			entity,
			new Dictionary<Type, object> { { typeof(bool), true } }
		);

		// Assert
		world.TryGetComponent<int>(entity, out var intValue);
		intValue.Should().Be(42);
		world.TryGetComponent<string>(entity, out var stringValue);
		stringValue.Should().Be("Old");
		world.TryGetComponent<bool>(entity, out var boolValue);
		boolValue.Should().BeTrue();
	}


	[Fact]
	public void DestroyComponent_RemovesTypeAndPreservesOthers()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Old" },
		});

		// Act
		world.DestroyComponent(entity, typeof(string));

		// Assert
		world.TryGetComponent<int>(entity, out var intValue);
		intValue.Should().Be(42);
		world.TryGetComponent<string>(entity, out _).Should().BeFalse();
	}


	[Fact]
	public void DestroyComponent_RemovesSoleComponent_LeavesEmptyEntity()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		world.DestroyComponent(entity, typeof(int));

		// Assert
		world.HasEntity(entity).Should().BeTrue();
		world.TryGetComponent<int>(entity, out _).Should().BeFalse();
	}


	[Fact]
	public void AddNewComponents_AddsMultipleComponentsAndPreservesExisting()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		world.AddNewComponents(entity, new Dictionary<Type, object>
		{
			{ typeof(string), "New" },
			{ typeof(bool), true },
		});

		// Assert
		world.TryGetComponent<int>(entity, out var intValue);
		intValue.Should().Be(42);
		world.TryGetComponent<string>(entity, out var stringValue);
		stringValue.Should().Be("New");
		world.TryGetComponent<bool>(entity, out var boolValue);
		boolValue.Should().BeTrue();
	}


	[Fact]
	public void AddNewComponents_EmptyComponents_IsNoOp()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		world.AddNewComponents(entity, new Dictionary<Type, object>());

		// Assert
		world.HasEntity(entity).Should().BeTrue();
		world.TryGetComponent<int>(entity, out var intValue);
		intValue.Should().Be(42);
	}


	[Fact]
	public void UpdateComponent_DestroyedEntity_ThrowsDescriptiveException()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });
		world.DestroyEntity(entity);

		// Act
		Action act = () => world.UpdateComponent(entity, 99);

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void AddNewComponents_DestroyedEntity_ThrowsDescriptiveException()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });
		world.DestroyEntity(entity);

		// Act
		Action act = () => world.AddNewComponents(entity, new Dictionary<Type, object>
		{
			{ typeof(string), "test" },
		});

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void DestroyComponent_DestroyedEntity_ThrowsDescriptiveException()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });
		world.DestroyEntity(entity);

		// Act
		Action act = () => world.DestroyComponent(entity, typeof(int));

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void DestroyKey_DestroyedEntity_ThrowsDescriptiveException()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });
		world.DestroyEntity(entity);

		// Act
		Action act = () => world.DestroyEntity(entity);

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void UpdateComponent_MissingComponent_ThrowsDescriptiveException()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		Action act = () => world.UpdateComponent(entity, "test");

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void DestroyComponent_MissingComponent_ThrowsDescriptiveException()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		Action act = () => world.DestroyComponent(entity, typeof(string));

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}


	[Fact]
	public void AddNewComponents_ExistingComponent_ThrowsDescriptiveException()
	{
		// Arrange
		var world = new World(new ComponentEventHub(), new TypeSetComparer(),
			new TypeFullNameComparer(), new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		world.AddNewEntity(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		Action act = () => world.AddNewComponents(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 99 },
		});

		// Assert
		act.Should().Throw<InvalidOperationException>();
	}



	private struct TestStruct
	{
		public int Value { get; set; }
	}
}
