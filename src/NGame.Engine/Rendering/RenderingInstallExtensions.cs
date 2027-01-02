using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;

namespace NGame.Rendering;



public static class RenderingInstallExtensions
{
	extension(IHostApplicationBuilder builder)
	{
		/// <summary>
		/// Registers the engine-side scene pass, camera tracker and asset texture
		/// cache. The platform supplies <see cref="ITextureFactory"/> and
		/// <see cref="ITextureImageDecoder"/>.
		/// </summary>
		public IHostApplicationBuilder AddSceneRendering()
		{
			builder.Services.AddSingleton<AssetTextureCache>();
			builder.Services.AddSingleton<SceneRenderPass>();
			builder.Services.AddSingleton<IRenderPass>(
				services => services.GetRequiredService<SceneRenderPass>()
			);
			builder.Services.AddSingleton<SceneCamera>();
			return builder;
		}
	}


	extension(IHost app)
	{
		/// <summary>
		/// Starts tracking the scene camera component for rendering.
		/// </summary>
		public IHost UseSceneRendering()
		{
			app.UseComponentListener<SceneCamera, Camera>();
			return app;
		}
	}
}
