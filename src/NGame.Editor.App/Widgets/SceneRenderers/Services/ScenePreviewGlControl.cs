using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using NGame.Editor.App.Widgets.SceneRenderers.Views;
using NGame.Rendering;
using NGame.Rendering.SilkNet;

namespace NGame.Editor.App.Widgets.SceneRenderers.Services;



internal sealed class ScenePreviewGlControl : OpenGlControlBase
{
	private readonly SceneRenderViewModel _viewModel;

	private SilkNetRenderer? _renderer;
	private EditorSceneRenderPass? _renderPass;
	private IRenderPass[] _renderPasses = [];


	public ScenePreviewGlControl(SceneRenderViewModel viewModel)
	{
		_viewModel = viewModel;
		ClipToBounds = true;
	}


	public void RequestRender() => RequestNextFrameRendering();


	protected override void OnOpenGlInit(GlInterface gl)
	{
		_renderPass?.ClearTextures();
		_renderer?.Dispose();

		var renderer = new SilkNetRenderer(
			new SilkNetRendererOptions
			{
				GetProcAddress = name => gl.GetProcAddress(name),
			}
		);
		renderer.Initialize();

		var renderPass = new EditorSceneRenderPass(_viewModel, renderer);
		_renderer = renderer;
		_renderPass = renderPass;
		_renderPasses = [renderPass];
		RequestNextFrameRendering();
	}


	protected override void OnOpenGlDeinit(GlInterface gl)
	{
		_renderPass?.ClearTextures();
		_renderer?.Dispose();
		_renderPass = null;
		_renderer = null;
		_renderPasses = [];
	}


	protected override void OnOpenGlLost()
	{
		_renderer?.NotifyContextLost();
		_renderPass?.ClearTextures();
	}


	protected override void OnOpenGlRender(GlInterface gl, int fb)
	{
		var renderer = _renderer;
		if (renderer is null || !renderer.IsInitialized) return;

		var (width, height) = GetPixelSize();
		if (width <= 0 || height <= 0) return;

		var preview = _viewModel.Preview;
		var viewWidth = preview is { ViewWidth: > 0f } ? preview.ViewWidth : 20f;
		var projection = CameraMath.CreateOrthographicProjection(
			viewWidth,
			new Vector2(width, height)
		);

		renderer.Render(
			new RenderTarget(
				(uint)fb,
				width,
				height,
				new Vector4(0f, 0f, 0f, 1f)
			),
			new RenderView(Matrix4x4.Identity, projection),
			_renderPasses
		);
	}


	private (int Width, int Height) GetPixelSize()
	{
		var scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1d;
		return (
			(int)Math.Round(Bounds.Width * scaling),
			(int)Math.Round(Bounds.Height * scaling)
		);
	}
}
