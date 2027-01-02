using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.MemoryAllocations.CommonBuffers;
using NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;
using Silk.NET.Vulkan;
using VkImageAllocation = NGame.Rendering.Vulkan.MemoryAllocations.ImageAllocations.VkImage;

namespace NGame.Rendering.Vulkan;



internal readonly record struct VulkanTextureKey(
	uint Handle,
	int Width,
	int Height,
	int Generation
);



internal readonly record struct VulkanPixelRegion(
	int X,
	int Y,
	int Width,
	int Height
);



internal sealed class VulkanTextureEntry(
	VulkanTextureKey key,
	TextureFormat format,
	VkImageSampler image,
	DescriptorPool descriptorPool,
	DescriptorSet descriptorSet,
	int mipLevels
)
{
	public VulkanTextureKey Key { get; } = key;
	public TextureFormat Format { get; } = format;
	public VkImageSampler Image { get; } = image;
	public DescriptorPool DescriptorPool { get; } = descriptorPool;
	public DescriptorSet DescriptorSet { get; } = descriptorSet;
	public int MipLevels { get; } = mipLevels;
	public byte[] Pixels { get; set; } = [];
	public bool HasPendingUpload { get; set; }
	public bool PendingFullUpload { get; set; }
	public bool PendingTransition { get; set; }
	public VulkanPixelRegion? PendingRegion { get; set; }
	public bool Uploaded { get; set; }
	public bool Initialized { get; set; }
	public uint UsedFrameMask { get; set; }
}



internal sealed class VulkanTextureRegistry
{
	private const int Generation = 1;

	private readonly VulkanGraphicsContext _context;
	private readonly DescriptorSetLayout _textureDescriptorSetLayout;
	private readonly Dictionary<uint, VulkanTextureEntry> _entries = [];
	private readonly List<VulkanTextureEntry> _pendingUploads = [];
	private readonly List<VulkanTextureEntry> _retiredEntries = [];
	private readonly List<VulkanTextureEntry>[] _slotUsed;
	private uint _nextHandle = 1;
	private int _currentFrameSlot = -1;
	private bool _disposed;


	public DescriptorSetLayout TextureDescriptorSetLayout => _textureDescriptorSetLayout;


	public VulkanTextureRegistry(VulkanGraphicsContext context)
	{
		_context = context;
		_slotUsed = new List<VulkanTextureEntry>[VulkanFrameConstants.FramesInFlight];
		for (var slot = 0; slot < _slotUsed.Length; slot++)
		{
			_slotUsed[slot] = [];
		}

		_textureDescriptorSetLayout = VulkanDescriptorHelper.CreateLayout(
			context.Vk,
			context.Device,
			new DescriptorSetLayoutBinding
			{
				Binding = 0,
				DescriptorType = DescriptorType.CombinedImageSampler,
				DescriptorCount = 1,
				StageFlags = ShaderStageFlags.FragmentBit
			}
		);
	}


	public VulkanTextureEntry CreateWhiteTexture()
	{
		var texture = Create(
			1,
			1,
			TextureFormat.Rgba8,
			[byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue],
			SamplerFilter.Nearest,
			SamplerFilter.Nearest,
			WrapMode.ClampToEdge,
			WrapMode.ClampToEdge,
			false
		);

		return GetEntry(texture);
	}


	public VulkanTexture2D Create(
		int width,
		int height,
		TextureFormat format,
		ReadOnlySpan<byte> pixels,
		SamplerFilter minFilter,
		SamplerFilter magFilter,
		WrapMode wrapModeU,
		WrapMode wrapModeV,
		bool generateMipmaps
	)
	{
		ThrowIfDisposed();

		if (width <= 0 || height <= 0)
		{
			throw new ArgumentOutOfRangeException(
				nameof(width),
				"Texture dimensions must be positive."
			);
		}

		var rgba = pixels.IsEmpty
			? new byte[width * height * 4]
			: VulkanTexturePixelConverter.ToRgba(pixels, format, width * height);

		var mipLevels = generateMipmaps
			? CalculateMipLevels(width, height)
			: 1;

		var imageCreateInfo = new ImageCreateInfo
		{
			SType = StructureType.ImageCreateInfo,
			ImageType = ImageType.Type2D,
			Format = Format.R8G8B8A8Unorm,
			Extent = new Extent3D
			{
				Width = (uint)width,
				Height = (uint)height,
				Depth = 1
			},
			MipLevels = (uint)mipLevels,
			ArrayLayers = 1,
			Samples = SampleCountFlags.Count1Bit,
			Tiling = ImageTiling.Optimal,
			Usage =
				ImageUsageFlags.TransferDstBit |
				ImageUsageFlags.TransferSrcBit |
				ImageUsageFlags.SampledBit,
			SharingMode = SharingMode.Exclusive,
			InitialLayout = ImageLayout.Undefined
		};

		var image = _context.ImageAllocator.CreateVkImage(
				imageCreateInfo,
				new AllocationCreateInfo
				{
					LocationPreference = LocationPreference.PreferDevice
				},
				$"Texture {width}x{height}"
			)
			?? throw new InvalidOperationException("Unable to allocate Vulkan texture image.");

		var samplerInfo = CreateSamplerInfo(
			minFilter,
			magFilter,
			wrapModeU,
			wrapModeV,
			mipLevels > 1
		);
		var imageSampler = _context.ImageAllocator.CreateVkImageSampler(
			image,
			samplerInfo,
			ImageAspectFlags.ColorBit
		);

		var descriptorPool = VulkanDescriptorHelper.CreatePool(
			_context.Vk,
			_context.Device,
			1,
			new DescriptorPoolSize
			{
				Type = DescriptorType.CombinedImageSampler,
				DescriptorCount = 1
			}
		);
		var descriptorSet = VulkanDescriptorHelper.Allocate(
			_context.Vk,
			_context.Device,
			descriptorPool,
			_textureDescriptorSetLayout
		);
		VulkanDescriptorHelper.UpdateCombinedImageSampler(
			_context.Vk,
			_context.Device,
			descriptorSet,
			imageSampler.ImageView,
			imageSampler.Sampler
		);

		var handle = _nextHandle++;
		var key = new VulkanTextureKey(handle, width, height, Generation);
		var entry = new VulkanTextureEntry(
			key,
			format,
			imageSampler,
			descriptorPool,
			descriptorSet,
			mipLevels
		)
		{
			Pixels = rgba
		};

		_entries.Add(handle, entry);
		entry.PendingFullUpload = !pixels.IsEmpty;
		entry.PendingTransition = pixels.IsEmpty;
		EnqueueUpload(entry);

		return new VulkanTexture2D(key, format, this);
	}


	public void Update(
		VulkanTextureKey key,
		int x,
		int y,
		int width,
		int height,
		ReadOnlySpan<byte> pixels,
		TextureFormat format
	)
	{
		ThrowIfDisposed();
		var entry = GetEntry(key);

		if (
			x < 0 ||
			y < 0 ||
			width <= 0 ||
			height <= 0 ||
			x + width > key.Width ||
			y + height > key.Height
		)
		{
			throw new ArgumentOutOfRangeException(
				nameof(width),
				"Updated region is outside the texture."
			);
		}

		var rgba = VulkanTexturePixelConverter.ToRgba(pixels, format, width * height);

		var pixelsArray = entry.Pixels;
		for (var row = 0; row < height; row++)
		{
			var sourceOffset = row * width * 4;
			var destinationOffset = ((y + row) * key.Width + x) * 4;
			rgba.AsSpan(sourceOffset, width * 4)
				.CopyTo(pixelsArray.AsSpan(destinationOffset, width * 4));
		}

		if (!entry.Initialized)
		{
			entry.PendingFullUpload = true;
			entry.PendingRegion = null;
		}
		else if (!entry.PendingFullUpload)
		{
			var region = new VulkanPixelRegion(x, y, width, height);
			entry.PendingRegion = entry.PendingRegion is { } pendingRegion
				? Union(pendingRegion, region)
				: region;
		}

		EnqueueUpload(entry);
	}


	public VulkanTextureEntry Resolve(ITexture2D? texture)
	{
		if (texture is null)
		{
			throw new InvalidOperationException("Texture is null.");
		}

		var resolved = texture;
		while (resolved is ITexture2DProxy proxy)
		{
			resolved = proxy.InnerTexture;
		}

		if (resolved is not VulkanTexture2D vulkanTexture)
		{
			throw new InvalidOperationException(
				"Texture was not created by this renderer."
			);
		}

		if (!ReferenceEquals(vulkanTexture.Registry, this))
		{
			throw new InvalidOperationException(
				"Texture belongs to a different renderer."
			);
		}

		if (vulkanTexture.IsDisposed)
		{
			throw new InvalidOperationException("Texture has been disposed.");
		}

		var entry = GetEntry(vulkanTexture.Key);
		MarkUsed(entry, _currentFrameSlot);
		return entry;
	}


	public void BeginFrame(int frameSlot)
	{
		ThrowIfDisposed();
		if ((uint)frameSlot >= (uint)_slotUsed.Length)
		{
			throw new ArgumentOutOfRangeException(nameof(frameSlot));
		}

		ReleaseFrame(frameSlot);
		_currentFrameSlot = frameSlot;
	}


	public void EndFrame()
	{
		_currentFrameSlot = -1;
	}


	public void FlushUploads(CommandBuffer commandBuffer, int frameSlot)
	{
		ThrowIfDisposed();
		if (_pendingUploads.Count == 0) return;

		ulong totalStagingBytes = 0;
		foreach (var entry in _pendingUploads)
		{
			if (entry.PendingFullUpload)
			{
				totalStagingBytes += AlignUp((ulong)entry.Pixels.Length);
			}
			else if (entry.PendingRegion is { } region)
			{
				totalStagingBytes += AlignUp((ulong)region.Width * 4UL * (ulong)region.Height);
			}
		}

		_context.StagingBuffer.BeginBatch(frameSlot, totalStagingBytes);

		foreach (var entry in _pendingUploads)
		{
			var oldLayout = entry.Uploaded
				? ImageLayout.ShaderReadOnlyOptimal
				: ImageLayout.Undefined;

			if (entry.PendingFullUpload)
			{
				RecordFullUpload(commandBuffer, frameSlot, entry, oldLayout);
				entry.Initialized = true;
			}
			else if (entry.PendingRegion is { } region)
			{
				RecordRegionUpload(commandBuffer, frameSlot, entry, region, oldLayout);
			}
			else if (entry.PendingTransition)
			{
				RecordTransition(
					commandBuffer,
					entry,
					oldLayout,
					ImageLayout.ShaderReadOnlyOptimal
				);
			}

			entry.Uploaded = true;
			entry.HasPendingUpload = false;
			entry.PendingFullUpload = false;
			entry.PendingTransition = false;
			entry.PendingRegion = null;
			MarkUsed(entry, frameSlot);
		}

		_pendingUploads.Clear();
	}


	public void Unload(VulkanTextureKey key)
	{
		if (_disposed) return;
		if (key.Generation != Generation) return;
		if (!_entries.Remove(key.Handle, out var entry)) return;

		if (entry.HasPendingUpload || entry.UsedFrameMask != 0)
		{
			_retiredEntries.Add(entry);
			return;
		}

		DestroyEntry(entry);
	}


	public void UnloadAll()
	{
		if (_disposed) return;

		if (
			_entries.Count > 0 ||
			_retiredEntries.Count > 0 ||
			_pendingUploads.Count > 0
		)
		{
			_context.WaitIdle();
		}

		foreach (var entry in _entries.Values)
		{
			DestroyEntry(entry);
		}

		_entries.Clear();

		foreach (var entry in _retiredEntries)
		{
			DestroyEntry(entry);
		}

		_retiredEntries.Clear();
		_pendingUploads.Clear();

		foreach (var slotUsed in _slotUsed)
		{
			slotUsed.Clear();
		}
	}


	public unsafe void Dispose()
	{
		if (_disposed) return;
		UnloadAll();
		_disposed = true;
		_context.Vk.DestroyDescriptorSetLayout(
			_context.Device,
			_textureDescriptorSetLayout,
			null
		);
	}


	private VulkanTextureEntry GetEntry(ITexture2D texture)
	{
		var resolved = texture;
		while (resolved is ITexture2DProxy proxy)
		{
			resolved = proxy.InnerTexture;
		}

		if (resolved is not VulkanTexture2D vulkanTexture ||
			!ReferenceEquals(vulkanTexture.Registry, this))
		{
			throw new ArgumentException(
				"Texture was not created by this renderer.",
				nameof(texture)
			);
		}

		return GetEntry(vulkanTexture.Key);
	}


	private VulkanTextureEntry GetEntry(VulkanTextureKey key) =>
		_entries.TryGetValue(key.Handle, out var entry)
			? entry
			: throw new InvalidOperationException(
				"Texture belongs to a lost graphics context."
			);


	private unsafe void DestroyEntry(VulkanTextureEntry entry)
	{
		_context.Vk.DestroyDescriptorPool(_context.Device, entry.DescriptorPool, null);
		_context.ImageAllocator.FreeVkImageSampler(entry.Image);
	}


	private SamplerCreateInfo CreateSamplerInfo(
		SamplerFilter minFilter,
		SamplerFilter magFilter,
		WrapMode wrapModeU,
		WrapMode wrapModeV,
		bool hasMipmaps
	) =>
		new()
		{
			SType = StructureType.SamplerCreateInfo,
			MagFilter = magFilter.ToVulkanFilter(),
			MinFilter = minFilter.ToVulkanFilter(),
			MipmapMode = minFilter == SamplerFilter.Nearest
				? SamplerMipmapMode.Nearest
				: SamplerMipmapMode.Linear,
			AddressModeU = wrapModeU.ToVulkanAddressMode(),
			AddressModeV = wrapModeV.ToVulkanAddressMode(),
			AddressModeW = wrapModeU.ToVulkanAddressMode(),
			AnisotropyEnable = false,
			CompareEnable = false,
			MipLodBias = 0,
			MinLod = 0,
			MaxLod = hasMipmaps ? Vk.LodClampNone : 0,
			BorderColor = BorderColor.IntOpaqueBlack,
			UnnormalizedCoordinates = false
		};


	private void EnqueueUpload(VulkanTextureEntry entry)
	{
		if (entry.HasPendingUpload) return;

		entry.HasPendingUpload = true;
		_pendingUploads.Add(entry);
	}


	private static VulkanPixelRegion Union(
		VulkanPixelRegion first,
		VulkanPixelRegion second
	)
	{
		var left = Math.Min(first.X, second.X);
		var top = Math.Min(first.Y, second.Y);
		var right = Math.Max(first.X + first.Width, second.X + second.Width);
		var bottom = Math.Max(first.Y + first.Height, second.Y + second.Height);
		return new VulkanPixelRegion(left, top, right - left, bottom - top);
	}


	private void MarkUsed(VulkanTextureEntry entry, int frameSlot)
	{
		if ((uint)frameSlot >= (uint)_slotUsed.Length) return;

		var mask = 1u << frameSlot;
		if ((entry.UsedFrameMask & mask) != 0) return;

		entry.UsedFrameMask |= mask;
		_slotUsed[frameSlot].Add(entry);
	}


	private void ReleaseFrame(int frameSlot)
	{
		var mask = 1u << frameSlot;
		var used = _slotUsed[frameSlot];
		foreach (var entry in used)
		{
			entry.UsedFrameMask &= ~mask;
		}
		used.Clear();

		for (var index = _retiredEntries.Count - 1; index >= 0; index--)
		{
			var entry = _retiredEntries[index];
			if (entry.HasPendingUpload || entry.UsedFrameMask != 0) continue;

			DestroyEntry(entry);
			_retiredEntries.RemoveAt(index);
		}
	}


	private unsafe void RecordTransition(
		CommandBuffer commandBuffer,
		VulkanTextureEntry entry,
		ImageLayout oldLayout,
		ImageLayout newLayout
	)
	{
		var image = entry.Image.VkImage;
		var barrier = CreateImageBarrier(
			image.Image,
			oldLayout,
			newLayout,
			0,
			(uint)entry.MipLevels,
			oldLayout == ImageLayout.Undefined
				? 0
				: AccessFlags.ShaderReadBit,
			newLayout == ImageLayout.TransferDstOptimal
				? AccessFlags.TransferWriteBit
				: AccessFlags.ShaderReadBit
		);

		_context.Vk.CmdPipelineBarrier(
			commandBuffer,
			oldLayout == ImageLayout.Undefined
				? PipelineStageFlags.TopOfPipeBit
				: PipelineStageFlags.FragmentShaderBit,
			newLayout == ImageLayout.TransferDstOptimal
				? PipelineStageFlags.TransferBit
				: PipelineStageFlags.FragmentShaderBit,
			0,
			0,
			null,
			0,
			null,
			1,
			in barrier
		);
	}


	private void RecordFullUpload(
		CommandBuffer commandBuffer,
		int frameSlot,
		VulkanTextureEntry entry,
		ImageLayout oldLayout
	)
	{
		var stagingSlice = _context.StagingBuffer.Write(frameSlot, entry.Pixels);
		RecordUpload(
			commandBuffer,
			stagingSlice,
			entry,
			oldLayout,
			new Offset3D(0, 0, 0),
			entry.Image.VkImage.Extent
		);
	}


	private void RecordRegionUpload(
		CommandBuffer commandBuffer,
		int frameSlot,
		VulkanTextureEntry entry,
		VulkanPixelRegion region,
		ImageLayout oldLayout
	)
	{
		var stagingSlice = _context.StagingBuffer.WriteImageRegion(
			frameSlot,
			entry.Pixels,
			entry.Key.Width * 4,
			region.X,
			region.Y,
			region.Width,
			region.Height
		);
		RecordUpload(
			commandBuffer,
			stagingSlice,
			entry,
			oldLayout,
			new Offset3D(region.X, region.Y, 0),
			new Extent3D
			{
				Width = (uint)region.Width,
				Height = (uint)region.Height,
				Depth = 1
			}
		);
	}


	private unsafe void RecordUpload(
		CommandBuffer commandBuffer,
		StagingBufferSlice stagingSlice,
		VulkanTextureEntry entry,
		ImageLayout oldLayout,
		Offset3D imageOffset,
		Extent3D imageExtent
	)
	{
		var image = entry.Image.VkImage;
		var mipLevels = (uint)entry.MipLevels;

		RecordTransition(
			commandBuffer,
			entry,
			oldLayout,
			ImageLayout.TransferDstOptimal
		);

		var bufferImageCopy = new BufferImageCopy
		{
			BufferOffset = stagingSlice.Offset,
			BufferRowLength = 0,
			BufferImageHeight = 0,
			ImageSubresource =
			{
				AspectMask = ImageAspectFlags.ColorBit,
				MipLevel = 0,
				BaseArrayLayer = 0,
				LayerCount = 1
			},
			ImageOffset = imageOffset,
			ImageExtent = imageExtent
		};

		_context.Vk.CmdCopyBufferToImage(
			commandBuffer,
			stagingSlice.Buffer,
			image.Image,
			ImageLayout.TransferDstOptimal,
			1,
			in bufferImageCopy
		);

		if (mipLevels == 1)
		{
			var barrier = CreateImageBarrier(
				image.Image,
				ImageLayout.TransferDstOptimal,
				ImageLayout.ShaderReadOnlyOptimal,
				0,
				1,
				AccessFlags.TransferWriteBit,
				AccessFlags.ShaderReadBit
			);
			_context.Vk.CmdPipelineBarrier(
				commandBuffer,
				PipelineStageFlags.TransferBit,
				PipelineStageFlags.FragmentShaderBit,
				0,
				0,
				null,
				0,
				null,
				1,
				in barrier
			);
			return;
		}

		GenerateMipmaps(commandBuffer, image, mipLevels);
	}


	private static ulong AlignUp(ulong value)
	{
		const ulong alignment = 16;
		return (value + alignment - 1) & ~(alignment - 1);
	}


	private unsafe void GenerateMipmaps(
		CommandBuffer commandBuffer,
		VkImageAllocation image,
		uint mipLevels
	)
	{
		var width = image.Extent.Width;
		var height = image.Extent.Height;

		var firstBarrier = CreateImageBarrier(
			image.Image,
			ImageLayout.TransferDstOptimal,
			ImageLayout.TransferSrcOptimal,
			0,
			1,
			AccessFlags.TransferWriteBit,
			AccessFlags.TransferReadBit
		);
		_context.Vk.CmdPipelineBarrier(
			commandBuffer,
			PipelineStageFlags.TransferBit,
			PipelineStageFlags.TransferBit,
			0,
			0,
			null,
			0,
			null,
			1,
			in firstBarrier
		);

		for (uint level = 1; level < mipLevels; level++)
		{
			var nextWidth = Math.Max(width / 2, 1u);
			var nextHeight = Math.Max(height / 2, 1u);
			var blit = new ImageBlit
			{
				SrcSubresource =
				{
					AspectMask = ImageAspectFlags.ColorBit,
					MipLevel = level - 1,
					BaseArrayLayer = 0,
					LayerCount = 1
				},
				DstSubresource =
				{
					AspectMask = ImageAspectFlags.ColorBit,
					MipLevel = level,
					BaseArrayLayer = 0,
					LayerCount = 1
				}
			};
			blit.SrcOffsets.Element0 = new Offset3D(0, 0, 0);
			blit.SrcOffsets.Element1 = new Offset3D((int)width, (int)height, 1);
			blit.DstOffsets.Element0 = new Offset3D(0, 0, 0);
			blit.DstOffsets.Element1 = new Offset3D((int)nextWidth, (int)nextHeight, 1);

			_context.Vk.CmdBlitImage(
				commandBuffer,
				image.Image,
				ImageLayout.TransferSrcOptimal,
				image.Image,
				ImageLayout.TransferDstOptimal,
				1,
				in blit,
				Filter.Linear
			);

			var completedBarrier = CreateImageBarrier(
				image.Image,
				ImageLayout.TransferSrcOptimal,
				ImageLayout.ShaderReadOnlyOptimal,
				level - 1,
				1,
				AccessFlags.TransferReadBit,
				AccessFlags.ShaderReadBit
			);
			_context.Vk.CmdPipelineBarrier(
				commandBuffer,
				PipelineStageFlags.TransferBit,
				PipelineStageFlags.FragmentShaderBit,
				0,
				0,
				null,
				0,
				null,
				1,
				in completedBarrier
			);

			var isLastLevel = level + 1 >= mipLevels;
			var destinationBarrier = CreateImageBarrier(
				image.Image,
				ImageLayout.TransferDstOptimal,
				isLastLevel
					? ImageLayout.ShaderReadOnlyOptimal
					: ImageLayout.TransferSrcOptimal,
				level,
				1,
				AccessFlags.TransferWriteBit,
				isLastLevel
					? AccessFlags.ShaderReadBit
					: AccessFlags.TransferReadBit
			);
			_context.Vk.CmdPipelineBarrier(
				commandBuffer,
				PipelineStageFlags.TransferBit,
				isLastLevel
					? PipelineStageFlags.FragmentShaderBit
					: PipelineStageFlags.TransferBit,
				0,
				0,
				null,
				0,
				null,
				1,
				in destinationBarrier
			);

			width = nextWidth;
			height = nextHeight;
		}
	}


	private static ImageMemoryBarrier CreateImageBarrier(
		Image image,
		ImageLayout oldLayout,
		ImageLayout newLayout,
		uint baseMipLevel,
		uint levelCount,
		AccessFlags sourceAccess,
		AccessFlags destinationAccess
	) =>
		new()
		{
			SType = StructureType.ImageMemoryBarrier,
			OldLayout = oldLayout,
			NewLayout = newLayout,
			SrcQueueFamilyIndex = Vk.QueueFamilyIgnored,
			DstQueueFamilyIndex = Vk.QueueFamilyIgnored,
			Image = image,
			SubresourceRange =
			{
				AspectMask = ImageAspectFlags.ColorBit,
				BaseMipLevel = baseMipLevel,
				LevelCount = levelCount,
				BaseArrayLayer = 0,
				LayerCount = 1
			},
			SrcAccessMask = sourceAccess,
			DstAccessMask = destinationAccess
		};


	private static int CalculateMipLevels(int width, int height)
	{
		var size = Math.Max(width, height);
		var levels = 1;
		while (size > 1)
		{
			size /= 2;
			levels++;
		}

		return levels;
	}


	private void ThrowIfDisposed()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(VulkanTextureRegistry));
	}
}



internal sealed class VulkanTexture2D(
	VulkanTextureKey key,
	TextureFormat format,
	VulkanTextureRegistry registry
) : ITexture2D
{
	private bool _disposed;

	internal VulkanTextureKey Key { get; } = key;
	internal VulkanTextureRegistry Registry { get; } = registry;
	public bool IsDisposed => _disposed;
	public int Width => Key.Width;
	public int Height => Key.Height;
	public TextureFormat Format { get; } = format;


	public unsafe void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		Registry.Unload(Key);
	}
}



internal static class VulkanTexturePixelConverter
{
	public static byte[] ToRgba(
		ReadOnlySpan<byte> pixels,
		TextureFormat format,
		int pixelCount
	)
	{
		if (format == TextureFormat.Rgba8)
		{
			if (pixels.Length < pixelCount * 4)
			{
				throw new ArgumentException(
					"Rgba8 texture data must contain four bytes per pixel.",
					nameof(pixels)
				);
			}

			return pixels.ToArray();
		}

		if (pixels.Length != pixelCount)
		{
			throw new ArgumentException(
				"Alpha8 texture data must contain one byte per pixel.",
				nameof(pixels)
			);
		}

		var rgba = new byte[pixelCount * 4];
		for (var index = 0; index < pixelCount; index++)
		{
			var offset = index * 4;
			rgba[offset] = byte.MaxValue;
			rgba[offset + 1] = byte.MaxValue;
			rgba[offset + 2] = byte.MaxValue;
			rgba[offset + 3] = pixels[index];
		}

		return rgba;
	}
}



internal static class VulkanTextureEnumMapper
{
	public static Filter ToVulkanFilter(this SamplerFilter filter) =>
		filter switch
		{
			SamplerFilter.Nearest => Filter.Nearest,
			SamplerFilter.Linear => Filter.Linear,
			_ => throw new ArgumentOutOfRangeException(nameof(filter))
		};


	public static SamplerAddressMode ToVulkanAddressMode(this WrapMode wrapMode) =>
		wrapMode switch
		{
			WrapMode.Repeat => SamplerAddressMode.Repeat,
			WrapMode.ClampToBorder => SamplerAddressMode.ClampToBorder,
			WrapMode.ClampToEdge => SamplerAddressMode.ClampToEdge,
			WrapMode.MirroredRepeat => SamplerAddressMode.MirroredRepeat,
			_ => throw new ArgumentOutOfRangeException(nameof(wrapMode))
		};
}




