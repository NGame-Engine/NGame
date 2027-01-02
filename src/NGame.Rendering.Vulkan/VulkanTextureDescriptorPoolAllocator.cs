using NGame.Rendering.Vulkan.Base;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan;



internal sealed class VulkanTextureDescriptorPoolAllocator : IDisposable
{
	private const uint SetsPerPool = 256;

	private readonly VulkanGraphicsContext _context;
	private readonly DescriptorSetLayout _layout;
	private readonly List<PoolState> _pools = [];
	private bool _disposed;


	public VulkanTextureDescriptorPoolAllocator(
		VulkanGraphicsContext context,
		DescriptorSetLayout layout
	)
	{
		_context = context;
		_layout = layout;
	}


	public DescriptorSet Allocate(out DescriptorPool pool)
	{
		ThrowIfDisposed();

		for (var index = _pools.Count - 1; index >= 0; index--)
		{
			var state = _pools[index];
			if (state.Allocated >= state.Capacity) continue;

			if (TryAllocate(state.Pool, out var descriptorSet))
			{
				state.Allocated++;
				pool = state.Pool;
				return descriptorSet;
			}
		}

		var newPool = CreatePool();
		var newState = new PoolState(newPool, SetsPerPool);
		_pools.Add(newState);

		var result = AllocateFromPool(newPool, out var newDescriptorSet);
		result.EnsureSuccess();
		newState.Allocated++;

		pool = newPool;
		return newDescriptorSet;
	}


	public unsafe void Free(DescriptorPool pool, DescriptorSet descriptorSet)
	{
		if (_disposed) return;

		foreach (var state in _pools)
		{
			if (state.Pool.Handle != pool.Handle) continue;

			var set = descriptorSet;
			_context.Vk
				.FreeDescriptorSets(_context.Device, pool, 1, &set)
				.EnsureSuccess();
			if (state.Allocated > 0) state.Allocated--;
			return;
		}

		throw new InvalidOperationException(
			"Texture descriptor set belongs to an unknown pool."
		);
	}


	public unsafe void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		foreach (var state in _pools)
		{
			_context.Vk.DestroyDescriptorPool(_context.Device, state.Pool, null);
		}

		_pools.Clear();
	}


	private unsafe bool TryAllocate(
		DescriptorPool pool,
		out DescriptorSet descriptorSet
	)
		=>
		AllocateFromPool(pool, out descriptorSet) == Result.Success;


	private unsafe Result AllocateFromPool(
		DescriptorPool pool,
		out DescriptorSet descriptorSet
	)
	{
		var layout = _layout;
		var allocateInfo = new DescriptorSetAllocateInfo
		{
			SType = StructureType.DescriptorSetAllocateInfo,
			DescriptorPool = pool,
			DescriptorSetCount = 1,
			PSetLayouts = &layout
		};

		return _context.Vk.AllocateDescriptorSets(
			_context.Device,
			in allocateInfo,
			out descriptorSet
		);
	}


	private DescriptorPool CreatePool()
	{
		return VulkanDescriptorHelper.CreatePool(
			_context.Vk,
			_context.Device,
			DescriptorPoolCreateFlags.FreeDescriptorSetBit,
			SetsPerPool,
			new DescriptorPoolSize
			{
				Type = DescriptorType.CombinedImageSampler,
				DescriptorCount = SetsPerPool
			}
		);
	}


	private void ThrowIfDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(
				nameof(VulkanTextureDescriptorPoolAllocator)
			);
		}
	}



	private sealed class PoolState(DescriptorPool pool, uint capacity)
	{
		public DescriptorPool Pool { get; } = pool;
		public uint Capacity { get; } = capacity;
		public uint Allocated { get; set; }
	}
}
