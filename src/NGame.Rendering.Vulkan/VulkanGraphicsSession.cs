using System.Numerics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NGame.Rendering;
using NGame.Rendering.Vulkan.Engine;
using Silk.NET.Core.Contexts;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan;



public sealed class VulkanGraphicsSession : IDisposable
{
	private readonly VulkanGraphicsContext _context;
	private readonly VulkanSwapChain _swapChain;
	private readonly VulkanRenderer _renderer;
	private Extent2D _desiredExtent;
	private bool _disposed;


	public ITextureFactory TextureFactory => _renderer;
	public Extent2D Extent => _swapChain.Extent;


	private VulkanGraphicsSession(
		VulkanGraphicsContext context,
		VulkanSwapChain swapChain,
		VulkanRenderer renderer,
		Extent2D initialExtent
	)
	{
		_context = context;
		_swapChain = swapChain;
		_renderer = renderer;
		_desiredExtent = initialExtent;
	}


	public static VulkanGraphicsSession Create(
		IVkSurface surface,
		Extent2D initialExtent,
		VulkanOptions? options = null,
		ILoggerFactory? loggerFactory = null
	)
	{
		options ??= new VulkanOptions();
		loggerFactory ??= NullLoggerFactory.Instance;

		var context = VulkanGraphicsContext.Create(surface, options, loggerFactory);
		try
		{
			var swapChain = new VulkanSwapChain(context, initialExtent);
			var renderer = new VulkanRenderer(context, swapChain.RenderPass);
			return new VulkanGraphicsSession(context, swapChain, renderer, initialExtent);
		}
		catch
		{
			context.Dispose();
			throw;
		}
	}


	public void Resize(Extent2D extent)
	{
		ThrowIfDisposed();
		_desiredExtent = extent;
		_swapChain.RequestResize(extent);
	}


	public void Render(
		in CameraRenderState view,
		ReadOnlySpan<IRenderPass> passes,
		Vector4 clearColor
	)
	{
		ThrowIfDisposed();

		if (_desiredExtent.Width == 0 || _desiredExtent.Height == 0) return;
		if (!_swapChain.BeginFrame(out var target)) return;

		_renderer.BeginFrame(target.FrameSlot);
		_renderer.Collect(in target, in view, passes);
		_renderer.FlushUploads(in target);
		_swapChain.BeginRenderPass(clearColor, in target);
		_renderer.Draw(in target);
		_swapChain.EndFrame();
		_renderer.EndFrame();
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_context.WaitIdle();
		_renderer.Dispose();
		_swapChain.Dispose();
		_context.Dispose();
	}


	private void ThrowIfDisposed()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(VulkanGraphicsSession));
	}
}

