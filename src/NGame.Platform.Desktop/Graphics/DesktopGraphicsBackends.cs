using System.Numerics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NGame.Rendering;
using NGame.Rendering.SilkNet;
using NGame.Rendering.Vulkan;
using Silk.NET.Core.Contexts;
using Silk.NET.Vulkan;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



internal interface IDesktopGraphicsBackend : IDisposable
{
	IView View { get; }
	ITextureFactory TextureFactory { get; }
	event Action? ContextRestored;

	void Render(
		in CameraRenderState cameraState,
		int width,
		int height,
		IRenderPass[] passes
	);
}



internal sealed class OpenGlDesktopBackend(
	IView view,
	SilkNetRenderer renderer
) : IDesktopGraphicsBackend
{
	public IView View { get; } = view;
	public ITextureFactory TextureFactory => renderer;
	public event Action? ContextRestored
	{
		add => renderer.ContextRestored += value;
		remove => renderer.ContextRestored -= value;
	}


	public static OpenGlDesktopBackend Create(
		ILoggerFactory loggerFactory,
		WindowSettings windowSettings
	)
	{
		var logger = loggerFactory.CreateLogger<OpenGlDesktopBackend>();
		var view = new ViewFactory(Options.Create(windowSettings)).Create();

		try
		{
			var contextSource = view as IGLContextSource
				?? throw new InvalidOperationException(
					"The window does not expose an OpenGL context."
				);
			var context = contextSource.GLContext
				?? throw new InvalidOperationException(
					"The window has no OpenGL context."
				);

			context.MakeCurrent();
			var renderer = new SilkNetRenderer(
				new SilkNetRendererOptions
				{
					GetProcAddress = name => context.GetProcAddress(name)
				}
			);
			renderer.Initialize();

			logger.LogInformation("Using OpenGL ES renderer");
			return new OpenGlDesktopBackend(view, renderer);
		}
		catch
		{
			DisposeView(view);
			throw;
		}
	}


	public void Render(
		in CameraRenderState cameraState,
		int width,
		int height,
		IRenderPass[] passes
	)
	{
		if (!renderer.IsInitialized) renderer.Initialize();

		renderer.Render(
			new RenderTarget(
				0u,
				width,
				height,
				new Vector4(0f, 0f, 0f, 1f)
			),
			new RenderView(cameraState.View, cameraState.ViewProjection),
			passes
		);
	}


	public void Dispose()
	{
		renderer.Dispose();
		DisposeView(View);
	}


	internal static void DisposeView(IView view)
	{
		if (view is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}
}



internal sealed class VulkanDesktopBackend(
	IView view,
	VulkanGraphicsSession session
) : IDesktopGraphicsBackend
{
	private Extent2D _lastExtent;
	private bool _disposed;

	public IView View { get; } = view;
	public ITextureFactory TextureFactory => session.TextureFactory;
	public event Action? ContextRestored
	{
		add { }
		remove { }
	}


	public static VulkanDesktopBackend Create(
		ILoggerFactory loggerFactory,
		WindowSettings windowSettings
	)
	{
		var logger = loggerFactory.CreateLogger<VulkanDesktopBackend>();
		var view = new VulkanViewFactory(Options.Create(windowSettings)).Create();

		try
		{
			var vkSurface = view.VkSurface
				?? throw new NotSupportedException(
					"Windowing platform does not expose a Vulkan surface."
				);

			var extent = CreateExtent(view);
			var session = VulkanGraphicsSession.Create(
				vkSurface,
				extent,
				new NGame.Rendering.Vulkan.Engine.VulkanOptions
				{
					ApplicationName = windowSettings.Title
				},
				loggerFactory
			);

			logger.LogInformation("Using Vulkan renderer");
			return new VulkanDesktopBackend(view, session)
			{
				_lastExtent = extent
			};
		}
		catch
		{
			OpenGlDesktopBackend.DisposeView(view);
			throw;
		}
	}


	public void Render(
		in CameraRenderState cameraState,
		int width,
		int height,
		IRenderPass[] passes
	)
	{
		if (_disposed || width <= 0 || height <= 0) return;

		var extent = new Extent2D
		{
			Width = (uint)width,
			Height = (uint)height
		};
		if (extent.Width != _lastExtent.Width || extent.Height != _lastExtent.Height)
		{
			_lastExtent = extent;
			session.Resize(extent);
		}

		session.Render(
			in cameraState,
			passes,
			new Vector4(0f, 0f, 0f, 1f)
		);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		session.Dispose();
		OpenGlDesktopBackend.DisposeView(View);
	}


	private static Extent2D CreateExtent(IView view)
	{
		var framebufferSize = view.FramebufferSize;
		return new Extent2D
		{
			Width = (uint)Math.Max(1, framebufferSize.X),
			Height = (uint)Math.Max(1, framebufferSize.Y)
		};
	}
}
