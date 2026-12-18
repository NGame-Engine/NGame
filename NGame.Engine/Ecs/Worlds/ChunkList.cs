using System.Runtime.InteropServices;

namespace NGame.Ecs.Worlds;



internal class ChunkList(Archetype archetype, ComponentTypeRegistry componentTypeRegistry)
{
	private readonly List<Chunk> _chunks = [];


	public Archetype Archetype => archetype;
	public Span<Chunk> ChunkSpan => CollectionsMarshal.AsSpan(_chunks);
	public bool HasChunks => _chunks.Count > 0;

	private int ChunkSize { get; set; } = 16;


	public Chunk GetChunkWithSpace()
	{
		var alreadyExistingChunkWithSpace = _chunks.FirstOrDefault(x => x.HasSpace);
		if (alreadyExistingChunkWithSpace != null) return alreadyExistingChunkWithSpace;

		ChunkSize = Math.Min(4096, ChunkSize * 2);
		var newChunk = Create();
		_chunks.Add(newChunk);
		return newChunk;
	}


	private Chunk Create()
	{
		var typeIndices = archetype.TypeIndices;

		var componentArrays =
			typeIndices
				.OrderBy(x => x.Value)
				.Select(x => componentTypeRegistry.CreateArray(x.Key, ChunkSize))
				.ToArray();

		return new Chunk(ChunkSize, componentArrays, typeIndices);
	}


	public void Remove(Chunk chunk)
	{
		_chunks.Remove(chunk);
	}
}
