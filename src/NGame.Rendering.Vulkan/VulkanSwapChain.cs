using System.Numerics;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Engine;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;
using Semaphore = Silk.NET.Vulkan.Semaphore;

namespace NGame.Rendering.Vulkan;



internal sealed class VulkanSwapChain : IDisposable
{
	private readonly VulkanGraphicsContext _context;
	private readonly KhrSwapchain _khrSwapchain;
	private readonly SurfaceFormatKHR _surfaceFormat;
	private readonly RenderPass _renderPass;
	private readonly FrameResources[] _frames;

	private CommandPool _commandPool;
	private SwapchainKHR _swapchain;
	private SwapchainImage[] _images = [];
	private Extent2D _extent;
	private Extent2D? _pendingExtent;
	private int _currentFrameIndex;
	private uint _currentImageIndex;
	private bool _disposed;


	public RenderPass RenderPass => _renderPass;
	public Extent2D Extent => _extent;
	public SurfaceFormatKHR SurfaceFormat => _surfaceFormat;
	public int FrameCount => VulkanFrameConstants.FramesInFlight;


	public VulkanSwapChain(
		VulkanGraphicsContext context,
		Extent2D initialExtent
	)
	{
		_context = context;

		if (
			!context.Vk.TryGetDeviceExtension(
				context.Instance,
				context.Device,
				out _khrSwapchain
			)
		)
		{
			throw new NotSupportedException("VK_KHR_swapchain extension not found.");
		}

		var formats = context.KhrSurface.GetSurfaceFormats(
			context.Surface,
			context.PhysicalDevice
		);
		if (formats.Length == 0)
		{
			throw new NotSupportedException("Vulkan surface has no formats.");
		}

		_surfaceFormat = SelectSurfaceFormat(formats);
		_renderPass = CreateRenderPass(_surfaceFormat.Format);
		_extent = initialExtent;
		CreateSwapChainResources(initialExtent);
		_frames = CreateFrameResources();
	}


	public void RequestResize(Extent2D extent) => _pendingExtent = extent;


	public unsafe bool BeginFrame(
		out VulkanRenderTarget target
	)
	{
		ThrowIfDisposed();
		target = default;

		if (_pendingExtent is { } pendingExtent)
		{
			_pendingExtent = null;
			if (pendingExtent.Width == 0 || pendingExtent.Height == 0)
			{
				return false;
			}

			if (
				pendingExtent.Width != _extent.Width ||
				pendingExtent.Height != _extent.Height
			)
			{
				RecreateSwapChain(pendingExtent);
			}
		}

		if (_extent.Width == 0 || _extent.Height == 0) return false;

		var vk = _context.Vk;
		var device = _context.Device;
		var frame = _frames[_currentFrameIndex];

		var renderFinishedFence = frame.RenderFinishedFence;
		vk.WaitForFences(device, 1, in renderFinishedFence, true, ulong.MaxValue)
			.EnsureSuccess();

		uint imageIndex = 0;
		var acquireResult = _khrSwapchain.AcquireNextImage(
			device,
			_swapchain,
			ulong.MaxValue,
			frame.ImageAvailableSemaphore,
			default,
			ref imageIndex
		);

		if (acquireResult == Result.ErrorOutOfDateKhr)
		{
			RecreateSwapChain(_extent);
			return false;
		}

		if (acquireResult != Result.Success && acquireResult != Result.SuboptimalKhr)
		{
			acquireResult.EnsureSuccess();
		}

		_currentImageIndex = imageIndex;

		vk.ResetFences(device, 1, in renderFinishedFence).EnsureSuccess();
		vk.ResetCommandBuffer(frame.CommandBuffer, CommandBufferResetFlags.None)
			.EnsureSuccess();

		var commandBuffer = frame.CommandBuffer;
		var beginInfo = new CommandBufferBeginInfo
		{
			SType = StructureType.CommandBufferBeginInfo
		};
		vk.BeginCommandBuffer(commandBuffer, in beginInfo).EnsureSuccess();

		target = new VulkanRenderTarget(commandBuffer, _currentFrameIndex, _extent);
		return true;
	}


	public unsafe void BeginRenderPass(
		Vector4 clearColor,
		in VulkanRenderTarget target
	)
	{
		ThrowIfDisposed();

		var commandBuffer = target.CommandBuffer;
		var clearValue = new ClearValue
		{
			Color = new ClearColorValue
			{
				Float32_0 = clearColor.X,
				Float32_1 = clearColor.Y,
				Float32_2 = clearColor.Z,
				Float32_3 = clearColor.W
			}
		};

		var renderPassBeginInfo = new RenderPassBeginInfo
		{
			SType = StructureType.RenderPassBeginInfo,
			RenderPass = _renderPass,
			Framebuffer = _images[_currentImageIndex].Framebuffer,
			RenderArea =
			{
				Offset = { X = 0, Y = 0 },
				Extent = _extent
			},
			ClearValueCount = 1,
			PClearValues = &clearValue
		};

		_context.Vk.CmdBeginRenderPass(
			commandBuffer,
			in renderPassBeginInfo,
			SubpassContents.Inline
		);
	}


	public unsafe void EndFrame()
	{
		ThrowIfDisposed();

		var vk = _context.Vk;
		var device = _context.Device;
		var frame = _frames[_currentFrameIndex];
		var commandBuffer = frame.CommandBuffer;

		vk.CmdEndRenderPass(commandBuffer);
		vk.EndCommandBuffer(commandBuffer).EnsureSuccess();

		var waitStage = PipelineStageFlags.ColorAttachmentOutputBit;
		var waitSemaphore = frame.ImageAvailableSemaphore;
		var signalSemaphore = _images[_currentImageIndex].RenderFinishedSemaphore;
		var submitInfo = new SubmitInfo
		{
			SType = StructureType.SubmitInfo,
			CommandBufferCount = 1,
			PCommandBuffers = &commandBuffer,
			WaitSemaphoreCount = 1,
			PWaitSemaphores = &waitSemaphore,
			PWaitDstStageMask = &waitStage,
			SignalSemaphoreCount = 1,
			PSignalSemaphores = &signalSemaphore
		};

		vk.QueueSubmit(
				_context.QueueManager.GraphicsQueue,
				1,
				in submitInfo,
				frame.RenderFinishedFence
			)
			.EnsureSuccess();

		var swapchain = _swapchain;
		var imageIndex = _currentImageIndex;
		var presentInfo = new PresentInfoKHR
		{
			SType = StructureType.PresentInfoKhr,
			WaitSemaphoreCount = 1,
			PWaitSemaphores = &signalSemaphore,
			SwapchainCount = 1,
			PSwapchains = &swapchain,
			PImageIndices = &imageIndex
		};

		var presentResult = _khrSwapchain.QueuePresent(
			_context.QueueManager.PresentQueue,
			in presentInfo
		);

		_currentFrameIndex = (_currentFrameIndex + 1) % VulkanFrameConstants.FramesInFlight;

		if (
			presentResult == Result.ErrorOutOfDateKhr ||
			presentResult == Result.SuboptimalKhr
		)
		{
			RecreateSwapChain(_extent);
			return;
		}

		presentResult.EnsureSuccess();
	}


	public unsafe void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_context.WaitIdle();

		foreach (var frame in _frames)
		{
			frame.Destroy(_context);
		}

		_context.Vk.DestroyCommandPool(_context.Device, _commandPool, null);
		DestroySwapChainResources();
		_context.Vk.DestroyRenderPass(_context.Device, _renderPass, null);
	}


	private void RecreateSwapChain(Extent2D requestedExtent)
	{
		_context.WaitIdle();
		DestroySwapChainResources();
		CreateSwapChainResources(requestedExtent);
	}


	private unsafe void CreateSwapChainResources(Extent2D requestedExtent)
	{
		var vk = _context.Vk;
		var device = _context.Device;
		var khrSurface = _context.KhrSurface;
		var physicalDevice = _context.PhysicalDevice;
		var surface = _context.Surface;

		khrSurface
			.GetPhysicalDeviceSurfaceCapabilities(physicalDevice, surface, out var capabilities)
			.EnsureSuccess();

		var extent = capabilities.CurrentExtent.Width != uint.MaxValue
			? capabilities.CurrentExtent
			: requestedExtent.Clamp(
				capabilities.MinImageExtent,
				capabilities.MaxImageExtent
			);

		if (extent.Width == 0 || extent.Height == 0)
		{
			_extent = extent;
			_swapchain = default;
			_images = [];
			return;
		}

		var imageCount = capabilities.MaxImageCount == 0
			? capabilities.MinImageCount + 1
			: Math.Min(
				capabilities.MinImageCount + 1,
				capabilities.MaxImageCount
			);

		var presentModes = khrSurface.GetPresentModes(surface, physicalDevice);
		var presentMode = presentModes.Contains(PresentModeKHR.MailboxKhr)
			? PresentModeKHR.MailboxKhr
			: PresentModeKHR.FifoKhr;

		var compositeAlpha = SelectCompositeAlpha(capabilities.SupportedCompositeAlpha);

		var queueFamilyIndices = _context.QueueFamilyConfiguration
			.GetFamiliesNeedingSwapchainAccess();

		var createInfo = new SwapchainCreateInfoKHR
		{
			SType = StructureType.SwapchainCreateInfoKhr,
			Surface = surface,
			MinImageCount = imageCount,
			ImageFormat = _surfaceFormat.Format,
			ImageColorSpace = _surfaceFormat.ColorSpace,
			ImageExtent = extent,
			ImageArrayLayers = 1,
			ImageUsage = ImageUsageFlags.ColorAttachmentBit,
			PreTransform = capabilities.CurrentTransform,
			CompositeAlpha = compositeAlpha,
			PresentMode = presentMode,
			Clipped = true,
			ImageSharingMode = queueFamilyIndices.Length > 1
				? SharingMode.Concurrent
				: SharingMode.Exclusive,
			QueueFamilyIndexCount = queueFamilyIndices.Length > 1
				? (uint)queueFamilyIndices.Length
				: 0
		};

		if (queueFamilyIndices.Length > 1)
		{
			fixed (uint* indicesPointer = queueFamilyIndices)
			{
				createInfo.PQueueFamilyIndices = indicesPointer;
				_khrSwapchain.CreateSwapchain(device, in createInfo, null, out _swapchain)
					.EnsureSuccess();
			}
		}
		else
		{
			_khrSwapchain.CreateSwapchain(device, in createInfo, null, out _swapchain)
				.EnsureSuccess();
		}

		uint actualImageCount = 0;
		_khrSwapchain.GetSwapchainImages(device, _swapchain, ref actualImageCount, null)
			.EnsureSuccess();

		var swapchainImages = new Image[actualImageCount];
		fixed (Image* imagesPointer = swapchainImages)
		{
			_khrSwapchain
				.GetSwapchainImages(device, _swapchain, ref actualImageCount, imagesPointer)
				.EnsureSuccess();
		}

		_images = new SwapchainImage[actualImageCount];
		for (var index = 0; index < actualImageCount; index++)
		{
			_images[index] = CreateSwapchainImage(swapchainImages[index], extent);
		}

		_extent = extent;
	}


	private unsafe SwapchainImage CreateSwapchainImage(Image image, Extent2D extent)
	{
		var vk = _context.Vk;
		var device = _context.Device;

		var imageViewCreateInfo = new ImageViewCreateInfo
		{
			SType = StructureType.ImageViewCreateInfo,
			Image = image,
			ViewType = ImageViewType.Type2D,
			Format = _surfaceFormat.Format,
			SubresourceRange =
			{
				AspectMask = ImageAspectFlags.ColorBit,
				BaseMipLevel = 0,
				LevelCount = 1,
				BaseArrayLayer = 0,
				LayerCount = 1
			}
		};

		vk.CreateImageView(device, in imageViewCreateInfo, null, out var imageView)
			.EnsureSuccess();

		var attachment = imageView;
		var framebufferCreateInfo = new FramebufferCreateInfo
		{
			SType = StructureType.FramebufferCreateInfo,
			RenderPass = _renderPass,
			AttachmentCount = 1,
			PAttachments = &attachment,
			Width = extent.Width,
			Height = extent.Height,
			Layers = 1
		};

		vk.CreateFramebuffer(device, in framebufferCreateInfo, null, out var framebuffer)
			.EnsureSuccess();

		var semaphoreCreateInfo = new SemaphoreCreateInfo
		{
			SType = StructureType.SemaphoreCreateInfo
		};
		vk.CreateSemaphore(device, in semaphoreCreateInfo, null, out var semaphore)
			.EnsureSuccess();

		return new SwapchainImage(image, imageView, framebuffer, semaphore);
	}


	private unsafe void DestroySwapChainResources()
	{
		var vk = _context.Vk;
		var device = _context.Device;

		foreach (var image in _images)
		{
			vk.DestroyFramebuffer(device, image.Framebuffer, null);
			vk.DestroyImageView(device, image.ImageView, null);
			vk.DestroySemaphore(device, image.RenderFinishedSemaphore, null);
		}

		_images = [];

		if (_swapchain.Handle != 0)
		{
			_khrSwapchain.DestroySwapchain(device, _swapchain, null);
			_swapchain = default;
		}
	}


	private unsafe RenderPass CreateRenderPass(Format format)
	{
		var vk = _context.Vk;
		var device = _context.Device;

		var colorAttachment = new AttachmentDescription
		{
			Format = format,
			Samples = SampleCountFlags.Count1Bit,
			LoadOp = AttachmentLoadOp.Clear,
			StoreOp = AttachmentStoreOp.Store,
			StencilLoadOp = AttachmentLoadOp.DontCare,
			StencilStoreOp = AttachmentStoreOp.DontCare,
			InitialLayout = ImageLayout.Undefined,
			FinalLayout = ImageLayout.PresentSrcKhr
		};

		var colorAttachmentReference = new AttachmentReference
		{
			Attachment = 0,
			Layout = ImageLayout.ColorAttachmentOptimal
		};

		var subpass = new SubpassDescription
		{
			PipelineBindPoint = PipelineBindPoint.Graphics,
			ColorAttachmentCount = 1,
			PColorAttachments = &colorAttachmentReference
		};

		var dependency = new SubpassDependency
		{
			SrcSubpass = Vk.SubpassExternal,
			DstSubpass = 0,
			SrcStageMask = PipelineStageFlags.ColorAttachmentOutputBit,
			DstStageMask = PipelineStageFlags.ColorAttachmentOutputBit,
			SrcAccessMask = 0,
			DstAccessMask = AccessFlags.ColorAttachmentWriteBit
		};

		var renderPassCreateInfo = new RenderPassCreateInfo
		{
			SType = StructureType.RenderPassCreateInfo,
			AttachmentCount = 1,
			PAttachments = &colorAttachment,
			SubpassCount = 1,
			PSubpasses = &subpass,
			DependencyCount = 1,
			PDependencies = &dependency
		};

		vk.CreateRenderPass(device, in renderPassCreateInfo, null, out var renderPass)
			.EnsureSuccess();
		return renderPass;
	}


	private unsafe FrameResources[] CreateFrameResources()
	{
		var vk = _context.Vk;
		var device = _context.Device;

		var commandPoolCreateInfo = new CommandPoolCreateInfo
		{
			SType = StructureType.CommandPoolCreateInfo,
			QueueFamilyIndex = _context.QueueManager.GraphicsQueue.FamilyIndex,
			Flags = CommandPoolCreateFlags.ResetCommandBufferBit
		};
		vk.CreateCommandPool(device, in commandPoolCreateInfo, null, out _commandPool)
			.EnsureSuccess();

		var commandBuffers = new CommandBuffer[VulkanFrameConstants.FramesInFlight];
		vk.AllocateCommandBuffers(
			device,
			[
				new CommandBufferAllocateInfo
				{
					SType = StructureType.CommandBufferAllocateInfo,
					CommandPool = _commandPool,
					Level = CommandBufferLevel.Primary,
					CommandBufferCount = (uint)commandBuffers.Length
				}
			],
			commandBuffers
		).EnsureSuccess();

		var frames = new FrameResources[VulkanFrameConstants.FramesInFlight];
		for (var index = 0; index < VulkanFrameConstants.FramesInFlight; index++)
		{
			var semaphoreCreateInfo = new SemaphoreCreateInfo
			{
				SType = StructureType.SemaphoreCreateInfo
			};
			vk.CreateSemaphore(device, in semaphoreCreateInfo, null, out var semaphore)
				.EnsureSuccess();

			var fenceCreateInfo = new FenceCreateInfo
			{
				SType = StructureType.FenceCreateInfo,
				Flags = FenceCreateFlags.SignaledBit
			};
			vk.CreateFence(device, in fenceCreateInfo, null, out var fence)
				.EnsureSuccess();

			frames[index] = new FrameResources(commandBuffers[index], semaphore, fence);
		}

		return frames;
	}


	private SurfaceFormatKHR SelectSurfaceFormat(SurfaceFormatKHR[] formats)
	{
		var preferredFormats = new[]
		{
			Format.B8G8R8A8Unorm,
			Format.R8G8B8A8Unorm,
			Format.B8G8R8A8Srgb,
			Format.R8G8B8A8Srgb
		};

		foreach (var preferred in preferredFormats)
		{
			var match = formats.FirstOrDefault(x =>
				x.Format == preferred &&
				x.ColorSpace == ColorSpaceKHR.SpaceSrgbNonlinearKhr
			);
			if (match.Format == preferred) return match;
		}

		foreach (var preferred in preferredFormats)
		{
			var match = formats.FirstOrDefault(x => x.Format == preferred);
			if (match.Format == preferred) return match;
		}

		var srgbFormat = formats.FirstOrDefault(x =>
			x.ColorSpace == ColorSpaceKHR.SpaceSrgbNonlinearKhr
		);
		return srgbFormat.Format != 0 ? srgbFormat : formats[0];
	}


	private static CompositeAlphaFlagsKHR SelectCompositeAlpha(
		CompositeAlphaFlagsKHR supported
	)
	{
		if (supported.HasFlag(CompositeAlphaFlagsKHR.OpaqueBitKhr))
		{
			return CompositeAlphaFlagsKHR.OpaqueBitKhr;
		}

		if (supported.HasFlag(CompositeAlphaFlagsKHR.PreMultipliedBitKhr))
		{
			return CompositeAlphaFlagsKHR.PreMultipliedBitKhr;
		}

		if (supported.HasFlag(CompositeAlphaFlagsKHR.PostMultipliedBitKhr))
		{
			return CompositeAlphaFlagsKHR.PostMultipliedBitKhr;
		}

		return CompositeAlphaFlagsKHR.InheritBitKhr;
	}


	private void ThrowIfDisposed()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(VulkanSwapChain));
	}



	private sealed class FrameResources(
		CommandBuffer commandBuffer,
		Semaphore imageAvailableSemaphore,
		Fence renderFinishedFence
	)
	{
		public CommandBuffer CommandBuffer { get; } = commandBuffer;
		public Semaphore ImageAvailableSemaphore { get; } = imageAvailableSemaphore;
		public Fence RenderFinishedFence { get; } = renderFinishedFence;


		public unsafe void Destroy(VulkanGraphicsContext context)
		{
			context.Vk.DestroyFence(context.Device, RenderFinishedFence, null);
			context.Vk.DestroySemaphore(context.Device, ImageAvailableSemaphore, null);
		}
	}



	private readonly record struct SwapchainImage(
		Image Image,
		ImageView ImageView,
		Framebuffer Framebuffer,
		Semaphore RenderFinishedSemaphore
	);
}
