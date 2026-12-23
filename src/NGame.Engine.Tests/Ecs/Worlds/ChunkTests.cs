using AwesomeAssertions;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class ChunkTests
{
	[Fact]
	public void Constructor_ShouldInitializeCorrectly()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};

		// Act
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		// Assert
		chunk.MaxSize.Should().Be(maxSize);
		chunk.HasSpace.Should().BeTrue();
		chunk.HasKeys.Should().BeFalse();
	}


	[Fact]
	public void AddKey_ShouldAddKeyAndComponentValues()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity = Guid.NewGuid();
		var componentValues = new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Hello" },
		};

		// Act
		var rowIndex = chunk.AddKey(entity, componentValues);

		// Assert
		chunk.HasKeys.Should().BeTrue();
		chunk.HasSpace.Should().BeTrue();

		var components = chunk.GetComponents(rowIndex);

		components.Should()
			.ContainKey(typeof(int))
			.And.ContainKey(typeof(string));

		components[typeof(int)].Should().Be(42);
		components[typeof(string)].Should().Be("Hello");
	}


	[Fact]
	public void GetSpan_ShouldReturnCorrectSpanForComponentType()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity = Guid.NewGuid();
		chunk.AddKey(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 99 },
			{ typeof(string), "Test" },
		});

		// Act
		var span = chunk.GetSpan<int>(typeIndices[typeof(int)]);

		// Assert
		span.Length.Should().Be(1);
		span[0].Should().Be(99);
	}


	[Fact]
	public void UpdateComponent_ShouldUpdateComponentValue()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity = Guid.NewGuid();
		var rowIndex = chunk.AddKey(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "OldValue" },
		});

		// Act
		chunk.UpdateComponent(rowIndex, "NewValue");

		// Assert
		var components = chunk.GetComponents(rowIndex);
		components[typeof(string)].Should().Be("NewValue");
	}


	[Fact]
	public void TryGet_ComponentPresent_ReturnsTrueAndValue()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity = Guid.NewGuid();
		var rowIndex = chunk.AddKey(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Hello" },
		});

		// Act
		var foundInt = chunk.TryGet<int>(rowIndex, out var intValue);
		var foundString = chunk.TryGet<string>(rowIndex, out var stringValue);

		// Assert
		foundInt.Should().BeTrue();
		intValue.Should().Be(42);
		foundString.Should().BeTrue();
		stringValue.Should().Be("Hello");
	}


	[Fact]
	public void TryGet_ComponentTypeAbsent_ReturnsFalse()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity = Guid.NewGuid();
		var rowIndex = chunk.AddKey(entity, new Dictionary<Type, object> { { typeof(int), 42 } });

		// Act
		var found = chunk.TryGet<string>(rowIndex, out var value);

		// Assert
		found.Should().BeFalse();
		value.Should().BeNull();
	}


	[Fact]
	public void RemoveKey_ShouldRemoveEntityAndComponents()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity = Guid.NewGuid();
		var rowIndex = chunk.AddKey(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 1 },
			{ typeof(string), "Value" },
		});

		// Act
		chunk.RemoveKey(rowIndex);

		// Assert
		chunk.HasKeys.Should().BeFalse();
		chunk.GetKeySpan().Length.Should().Be(0);
		chunk.GetSpan<int>(typeIndices[typeof(int)]).Length.Should().Be(0);
	}


	[Fact]
	public void RemoveKey_ShouldShiftRemainingEntitiesCorrectly()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity1 = Guid.NewGuid();
		var entity2 = Guid.NewGuid();
		chunk.AddKey(entity1, new Dictionary<Type, object>
		{
			{ typeof(int), 1 },
			{ typeof(string), "Value1" },
		});
		chunk.AddKey(entity2, new Dictionary<Type, object>
		{
			{ typeof(int), 2 },
			{ typeof(string), "Value2" },
		});

		// Act
		var swappedEntity = chunk.RemoveKey(0);

		// Assert
		swappedEntity.Should().Be(entity2);
		chunk.HasKeys.Should().BeTrue();
		var span = chunk.GetSpan<int>(typeIndices[typeof(int)]);
		span.Length.Should().Be(1);
		span[0].Should().Be(2);
	}


	[Fact]
	public void GetKeySpan_ShouldReturnSpanOfKeys()
	{
		// Arrange
		int maxSize = 10;
		var componentArrays = new Array[] { new int[10], new string[10] };
		var typeIndices = new Dictionary<Type, int>
		{
			{ typeof(int), 0 },
			{ typeof(string), 1 },
		};
		var chunk = new Chunk(maxSize, componentArrays, typeIndices);

		var entity = Guid.NewGuid();
		chunk.AddKey(entity, new Dictionary<Type, object>
		{
			{ typeof(int), 42 },
			{ typeof(string), "Hello" },
		});

		// Act
		var keySpan = chunk.GetKeySpan();

		// Assert
		keySpan.Length.Should().Be(1);
		keySpan[0].Should().Be(entity);
	}
}
