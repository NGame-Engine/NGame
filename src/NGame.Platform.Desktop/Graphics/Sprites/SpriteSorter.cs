using System.Numerics;
using System.Runtime.InteropServices;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Sprites;



internal class SpriteSorter
{
	private const int InitialSize = 100;

	private GpuSprite[] _gpuSprites = new GpuSprite[InitialSize];
	private GpuSprite[] _sortedGpuSprites = new GpuSprite[InitialSize];
	private SortKey[] _sortKeys = new SortKey[InitialSize];
	private readonly List<TextureBatch> _batches = [];

	public int VisibleCount { get; private set; }
	public int Capacity { get; private set; } = InitialSize;
	public bool CapacityHasChanged { get; private set; }


	public void PrepareFrame()
	{
		CapacityHasChanged = false;
		VisibleCount = 0;
	}


	public void Add(
		in SpriteRenderer renderer,
		in SpriteMaterial material,
		in Matrix4x4 matrix,
		float depth
	)
	{
		EnsureCapacity(VisibleCount + 1);

		ref var sprite = ref _gpuSprites[VisibleCount];
		sprite.Color = (Vector4)renderer.Color / 255f;
		sprite.RectangleId = material.RectangleId;
		sprite.Offset = material.Offset;
		sprite.Transform = matrix;

		_sortKeys[VisibleCount] =
			new SortKey(depth, material.TextureId, VisibleCount);

		VisibleCount++;
	}


	public SortResult Sort()
	{
		var sortKeys = _sortKeys.AsSpan(0, VisibleCount);
		sortKeys.Sort();

		var collected = _gpuSprites.AsSpan(0, VisibleCount);
		var sorted = _sortedGpuSprites.AsSpan(0, VisibleCount);
		for (var i = 0; i < VisibleCount; i++)
		{
			sorted[i] = collected[sortKeys[i].Index];
		}

		_batches.Clear();

		if (VisibleCount <= 0)
		{
			return new SortResult(
				sorted,
				CollectionsMarshal.AsSpan(_batches)
			);
		}


		var startIndex = 0;
		var currentTextureId = _sortKeys[0].TextureId;

		for (var i = 1; i < VisibleCount; i++)
		{
			var textureId = _sortKeys[i].TextureId;
			if (textureId == currentTextureId) continue;

			_batches.Add(new TextureBatch(currentTextureId, startIndex, i));
			startIndex = i;
			currentTextureId = textureId;
		}

		_batches.Add(new TextureBatch(currentTextureId, startIndex, VisibleCount));


		return new SortResult(
			sorted,
			CollectionsMarshal.AsSpan(_batches)
		);
	}


	private void EnsureCapacity(int capacity)
	{
		if (_gpuSprites.Length >= capacity) return;

		var newCapacity = Math.Max(capacity, _gpuSprites.Length * 2);
		_gpuSprites = new GpuSprite[newCapacity];
		_sortedGpuSprites = new GpuSprite[newCapacity];
		_sortKeys = new SortKey[newCapacity];
		Capacity = newCapacity;
		CapacityHasChanged = true;
	}



	public readonly ref struct SortResult(
		ReadOnlySpan<GpuSprite> sprites,
		ReadOnlySpan<TextureBatch> batches
	)
	{
		public readonly ReadOnlySpan<GpuSprite> Sprites = sprites;
		public readonly ReadOnlySpan<TextureBatch> Batches = batches;
	}



	public readonly struct TextureBatch(uint textureId, int startIndex, int endIndex)
	{
		public uint TextureId { get; } = textureId;
		public int StartIndex { get; } = startIndex;
		public int Count => endIndex - StartIndex;
	}



	private readonly record struct SortKey(
		float Depth,
		uint TextureId,
		int Index
	) : IComparable<SortKey>
	{
		public int CompareTo(SortKey other)
		{
			var depthComparison = -Depth.CompareTo(other.Depth);
			if (depthComparison != 0) return depthComparison;

			var textureComparison = TextureId.CompareTo(other.TextureId);
			return textureComparison != 0
				? textureComparison
				: Index.CompareTo(other.Index);
		}
	}
}
