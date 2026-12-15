using FontStashSharp;
using FontStashSharp.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Myra;
using Myra.Platform;
using NGame.Assets;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Apis;
using NGame.Platform.Desktop.Graphics.Common;
using NGame.Platform.Desktop.Graphics.Gui;
using NGame.Platform.Desktop.Graphics.Sprites;
using NGame.Platform.Desktop.Graphics.Texts;
using NGame.Platform.Desktop.Graphics.TileMaps;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace NGame.Platform.Desktop.Graphics;



public static class OpenGl2DInstaller
{
	public static IHostApplicationBuilder AddOpenGl2D(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.Configure<WindowSettings>(
			builder.Configuration.GetSection(WindowSettings.JsonKey));

		builder.Services.AddFactory<IView, ViewFactory>();

		builder.Services.AddSingleton(services =>
			services.GetRequiredService<IView>().CreateOpenGL());

		builder.Services.AddSingleton<RenderSystem>();


		builder.Services.AddSingleton<CameraUpdater>();


		builder.Services.AddSingleton<LowLevelCalls>();

		builder.Services.AddSingleton<TextureRegistry>();
		builder.Services.AddSingleton<TextureAssetLoader>();

		builder.Services.AddSingleton<ShaderApi>();
		builder.Services.AddSingleton<TextApi>();
		builder.Services.AddFactory<QuadApi, QuadApiFactory>();


		builder.Services.AddFactory<GlobalDataBuffer, GlobalDataBufferFactory>();

		builder.Services.AddFactory<QuadShader, QuadShaderFactory>();


		builder.Services.AddSingleton<TextSystem>();
		builder.Services.AddSingleton<IFontRenderer, FontStashRenderer2>();
		builder.Services.AddSingleton<ITexture2DManager, Texture2DManager>();
		builder.Services.AddSingleton<ITextShapingInfoProvider, FontSystem>();


		builder.Services.AddSingleton<GuiRendererSystem>();
		builder.Services.AddSingleton<IMyraPlatform, MyraPlatform>();
		builder.Services.AddSingleton<INgMyraRenderer, MyraRenderer>();


		builder.Services.AddFactory<TileMapSystem, TileMapSystemFactory>();
		builder.Services.AddSingleton<TileMapInstanceFactory>();
		builder.Services.AddSingleton<DrawTileMapsQuery>();


		builder.Services.AddFactory<SpriteSystem, SpriteSystemFactory>();
		builder.Services.AddSingleton<SpriteSorter>();
		builder.Services.AddFactory<AtlasBuffer, AtlasBufferFactory>();


		builder.Services.AddTransient<ViewEventConnector>();

		builder.AddJsonContext(GraphicsComponentContext.Default);

		return builder;
	}



	extension(IHost app)
	{
		internal IHost BeforeViewDestroyed<TService>(Action<TService> action)
			where TService : notnull
		{
			var view = app.Services.GetRequiredService<IView>();
			var service = app.Services.GetRequiredService<TService>();
			view.Closing += () => action(service);

			return app;
		}


		public IHost WhenResizingFramebuffer<TService>(
			Func<TService, Action<Vector2D<int>>> action
		)
			where TService : notnull
		{
			var lifeCycle = app.Services.GetRequiredService<IView>();
			var service = app.Services.GetRequiredService<TService>();
			lifeCycle.FramebufferResize += action(service);

			return app;
		}


		public IHost UseOpenGl2D()
		{
			var viewEventConnector =
				app.Services.GetRequiredService<ViewEventConnector>();
			viewEventConnector.ConnectViewEvents();

			var myraPlatform = app.Services.GetRequiredService<IMyraPlatform>();
			MyraEnvironment.Platform = myraPlatform;

			var jsonOptions =
				app.Services.GetRequiredService<INGameJsonSerializerOptions>();

			return app
				.UseComponentListener<CameraUpdater, Camera>()
				.UseComponentListener<TileMapSystem, TileMapRenderer>()
				.UseComponentListener<SpriteSystem, SpriteRenderer>()
				.UseComponentSerializer(jsonOptions.GetComponentTypeInfo<GuiRenderer>())
				.UseComponentListener<GuiRendererSystem, GuiRenderer>()
				.UseComponentSerializer(jsonOptions.GetComponentTypeInfo<FontRenderer>())
				.UseComponentListener<TextSystem, FontRenderer>()
				.WhenResizingFramebuffer((INgMyraRenderer x) => x.Resize)
				.BeforeViewDestroyed((QuadApi x) => x.Destroy())
				.BeforeViewDestroyed((TextApi x) => x.Destroy())
				.BeforeViewDestroyed((TextureRegistry x) => x.UnloadAllTextures())
				.BeforeViewDestroyed((GlobalDataBuffer x) => x.Destroy())
				.BeforeViewDestroyed((RenderSystem x) => x.Destroy());
		}
	}
}
