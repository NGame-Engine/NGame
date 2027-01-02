using System.Numerics;
using NGame.Rendering;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.Graphics;
using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan;



internal readonly record struct VulkanRenderTarget(
	CommandBuffer CommandBuffer,
	int FrameSlot,
	Extent2D Extent
);



internal sealed class VulkanRenderer : ITextureFactory, IDisposable
{
	private readonly VulkanGraphicsContext _context;
	private readonly RenderList _renderList = new(3);
	private readonly VulkanTextureRegistry _textures;
	private readonly VulkanSpritePipeline _spritePipeline;
	private readonly VulkanTileMapPipeline _tileMapPipeline;
	private readonly VulkanTrianglePipeline _trianglePipeline;
	private bool _disposed;


	public int ResourceGeneration => 1;


	public VulkanRenderer(
		VulkanGraphicsContext context,
		RenderPass renderPass
	)
	{
		_context = context;
		_textures = new VulkanTextureRegistry(context);
		var whiteTexture = _textures.CreateWhiteTexture();

		_spritePipeline = new VulkanSpritePipeline(
			context,
			renderPass,
			_textures,
			VulkanFrameConstants.FramesInFlight
		);
		_tileMapPipeline = new VulkanTileMapPipeline(
			context,
			renderPass,
			_textures,
			VulkanFrameConstants.FramesInFlight
		);
		_trianglePipeline = new VulkanTrianglePipeline(
			context,
			renderPass,
			_textures,
			whiteTexture,
			VulkanFrameConstants.FramesInFlight
		);
	}


	public void BeginFrame(int frameSlot)
	{
		ThrowIfDisposed();
		_textures.BeginFrame(frameSlot);
	}


	public void Collect(
		in VulkanRenderTarget target,
		in CameraRenderState view,
		ReadOnlySpan<IRenderPass> passes
	)
	{
		ThrowIfDisposed();

		_renderList.BeginFrame();
		_spritePipeline.BeginFrame();
		_tileMapPipeline.BeginFrame();
		_trianglePipeline.BeginFrame();

		var viewportSize = new Vector2(target.Extent.Width, target.Extent.Height);
		var frame = new VulkanRenderFrame(
			_renderList,
			_spritePipeline,
			_tileMapPipeline,
			_trianglePipeline,
			viewportSize,
			view.View,
			view.ViewProjection
		);

		foreach (var pass in passes)
		{
			pass.Collect(frame);
		}

		_renderList.SortAndGroup();

		_spritePipeline.Prepare(
			_renderList.GetPipelineItems(0),
			target.FrameSlot,
			in view
		);
		_tileMapPipeline.Prepare(
			_renderList.GetPipelineItems(1),
			target.FrameSlot,
			in view
		);
		_trianglePipeline.Prepare(
			_renderList.GetPipelineItems(2),
			target.FrameSlot,
			in view
		);
	}


	public void FlushUploads(in VulkanRenderTarget target)
	{
		ThrowIfDisposed();
		_textures.FlushUploads(target.CommandBuffer, target.FrameSlot);
	}


	public void Draw(in VulkanRenderTarget target)
	{
		ThrowIfDisposed();

		VulkanGraphicsPipelineHelper.SetFullViewport(
			_context,
			target.CommandBuffer,
			target.Extent
		);

		foreach (var run in _renderList.Runs)
		{
			var items = _renderList.Items.Slice(run.Start, run.Count);
			switch (run.PipelineIndex)
			{
				case 0:
					_spritePipeline.DrawRun(
						items,
						target.FrameSlot,
						target.CommandBuffer,
						target.Extent
					);
					break;
				case 1:
					_tileMapPipeline.DrawRun(
						items,
						target.FrameSlot,
						target.CommandBuffer,
						target.Extent
					);
					break;
				case 2:
					_trianglePipeline.DrawRun(
						items,
						target.FrameSlot,
						target.CommandBuffer,
						target.Extent
					);
					break;
			}
		}
	}


	public void EndFrame()
	{
		_textures.EndFrame();
	}


	public ITexture2D CreateTexture(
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
		return _textures.Create(
			width,
			height,
			format,
			pixels,
			minFilter,
			magFilter,
			wrapModeU,
			wrapModeV,
			generateMipmaps
		);
	}


	public void UpdateTexture(
		ITexture2D texture,
		int x,
		int y,
		int width,
		int height,
		ReadOnlySpan<byte> pixels
	)
	{
		ThrowIfDisposed();

		var resolved = texture;
		while (resolved is ITexture2DProxy proxy)
		{
			resolved = proxy.InnerTexture;
		}

		if (resolved is not VulkanTexture2D vulkanTexture)
		{
			throw new ArgumentException(
				"Texture was not created by this renderer.",
				nameof(texture)
			);
		}

		_textures.Update(
			vulkanTexture.Key,
			x,
			y,
			width,
			height,
			pixels,
			vulkanTexture.Format
		);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_context.WaitIdle();

		_spritePipeline.Dispose();
		_tileMapPipeline.Dispose();
		_trianglePipeline.Dispose();
		_textures.Dispose();
	}


	private void ThrowIfDisposed()
	{
		if (_disposed) throw new ObjectDisposedException(nameof(VulkanRenderer));
	}
}
