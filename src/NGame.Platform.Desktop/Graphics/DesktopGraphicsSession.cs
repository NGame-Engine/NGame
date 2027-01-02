using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NGame.Rendering;
using NGame.Rendering.SilkNet;
using NGame.Rendering.Vulkan;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



public sealed class DesktopGraphicsSession : IDisposable
{
	private readonly IDesktopGraphicsBackend _backend;
	private bool _disposed;


	public IView View => _backend.View;
	public ITextureFactory TextureFactory => _backend.TextureFactory;
	public DesktopGraphicsBackend Backend { get; }
	public event Action? ContextRestored
	{
		add => _backend.ContextRestored += value;
		remove => _backend.ContextRestored -= value;
	}


	public DesktopGraphicsSession(
		ILoggerFactory loggerFactory,
		IOptions<DesktopGraphicsSettings> graphicsSettings,
		IOptions<WindowSettings> windowSettings
	)
	{
		var logger = loggerFactory.CreateLogger<DesktopGraphicsSession>();
		var settings = windowSettings.Value;
		var requested = graphicsSettings.Value.Backend;

		IDesktopGraphicsBackend? backend = null;
		if (requested != DesktopGraphicsBackend.OpenGl)
		{
			try
			{
				backend = VulkanDesktopBackend.Create(loggerFactory, settings);
			}
			catch (Exception exception) when (requested == DesktopGraphicsBackend.Auto)
			{
				logger.LogWarning(
					exception,
					"Vulkan renderer is unavailable; falling back to OpenGL ES"
				);
			}
		}

		if (backend == null)
		{
			backend = OpenGlDesktopBackend.Create(loggerFactory, settings);
		}

		_backend = backend;
		Backend = backend is VulkanDesktopBackend
			? DesktopGraphicsBackend.Vulkan
			: DesktopGraphicsBackend.OpenGl;
	}


	public void Render(
		in CameraRenderState cameraState,
		int width,
		int height,
		IRenderPass[] passes
	)
	{
		if (_disposed) return;
		_backend.Render(in cameraState, width, height, passes);
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		_backend.Dispose();
	}
}
