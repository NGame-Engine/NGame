using AwesomeAssertions;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class ChunkListTests
{
	[Fact]
	public void Constructor_ShouldInitializeCorrectly()
	{
		// Arrange
		var archetype = new Archetype([typeof(int), typeof(string)]);

		// Act
		var chunkList = new ChunkList(archetype, new ComponentTypeRegistry());

		// Assert
		chunkList.HasChunks.Should().BeFalse();
		chunkList.ChunkSpan.Length.Should().Be(0);
	}


	[Fact]
	public void GetChunkWithSpace_ShouldCreateNewChunk_WhenNoChunksExist()
	{
		// Arrange
		var archetype = new Archetype([typeof(int), typeof(string)]);
		var chunkList = new ChunkList(archetype, new ComponentTypeRegistry());

		// Act
		var chunk = chunkList.GetChunkWithSpace();

		// Assert
		chunkList.HasChunks.Should().BeTrue();
		chunkList.ChunkSpan.Length.Should().Be(1);
		chunk.MaxSize.Should().Be(32);
		chunk.HasSpace.Should().BeTrue();
	}


	[Fact]
	public void GetChunkWithSpace_ShouldReturnExistingChunk_WhenSpaceIsAvailable()
	{
		// Arrange
		var archetype = new Archetype([typeof(int), typeof(string)]);
		var chunkList = new ChunkList(archetype, new ComponentTypeRegistry());

		var chunk1 = chunkList.GetChunkWithSpace();
		chunkList.GetChunkWithSpace();

		// Act
		var chunkWithSpace = chunkList.GetChunkWithSpace();

		// Assert
		chunkList.ChunkSpan.Length.Should().Be(1); // No new chunk created
		chunkWithSpace.Should().BeSameAs(chunk1); // Reuses the existing chunk
	}


	[Fact]
	public void GetChunkWithSpace_ShouldCreateNewChunk_WhenNoSpaceIsAvailable()
	{
		// Arrange
		var archetype = new Archetype([typeof(int), typeof(string)]);
		var chunkList = new ChunkList(archetype, new ComponentTypeRegistry());

		var chunk = chunkList.GetChunkWithSpace();

		// Simulate filling up the chunk (not directly testable due to private `_keys`).
		for (int i = 0; i < chunk.MaxSize; i++)
		{
			chunk.AddKey(Guid.NewGuid(), new Dictionary<Type, object>
			{
				{ typeof(int), i },
				{ typeof(string), "Value" + i },
			});
		}

		// Act
		var newChunk = chunkList.GetChunkWithSpace();

		// Assert
		chunkList.ChunkSpan.Length.Should().Be(2); // New chunk created
		newChunk.Should().NotBeSameAs(chunk);
		newChunk.MaxSize.Should().Be(64); // ChunkSize doubled
		newChunk.HasSpace.Should().BeTrue();
	}


	[Fact]
	public void Remove_ShouldRemoveChunk()
	{
		// Arrange
		var archetype = new Archetype([typeof(int), typeof(string)]);
		var chunkList = new ChunkList(archetype, new ComponentTypeRegistry());

		var chunk = chunkList.GetChunkWithSpace();

		// Act
		chunkList.Remove(chunk);

		// Assert
		chunkList.HasChunks.Should().BeFalse();
		chunkList.ChunkSpan.Length.Should().Be(0);
	}


	[Fact]
	public void GetChunkWithSpace_ShouldCreateChunksWithCorrectArchetype()
	{
		// Arrange
		Dictionary<Type, object> componentValues = new()
		{
			{ typeof(int), 42 },
			{ typeof(string), "Hello" },
		};
		var archetype = new Archetype([.. componentValues.Keys]);
		var chunkList = new ChunkList(archetype, new ComponentTypeRegistry());
		var entity = Guid.NewGuid();
		var rowIndex = chunkList.GetChunkWithSpace().AddKey(entity, componentValues);

		// Act
		var chunk = chunkList.GetChunkWithSpace();

		// Assert
		var componentSet = chunk.GetComponents(rowIndex);
		var componentTypes = componentSet.Keys;
		componentTypes.Should().BeEquivalentTo([typeof(int), typeof(string)]);
	}
}
