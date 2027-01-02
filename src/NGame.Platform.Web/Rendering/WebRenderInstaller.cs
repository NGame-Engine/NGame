using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Rendering;

namespace NGame.Platform.Web.Rendering;



public static class WebRenderInstaller
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddWebOpenGl2D(
			string canvasSelector = "#canvas"
		)
		{
			builder.Services.AddSingleton(
				new WebGlRendererOptions
				{
					CanvasSelector = canvasSelector,
				}
			);
			builder.Services.AddFactory<WebGlRenderer, WebGlRendererFactory>();
			builder.Services.AddSingleton(
				services => new RetainingTextureFactory(
					services.GetRequiredService<WebGlRenderer>()
				)
			);
			builder.Services.AddSingleton<ITextureFactory>(
				services => services.GetRequiredService<RetainingTextureFactory>()
			);
			builder.Services.AddSingleton<ITextureImageDecoder, WebTextureImageDecoder>();
			builder.AddSceneRendering();
			builder.Services.AddSingleton<WebRenderHost>();

			return builder;
		}
	}



	extension(IHost app)
	{
		public IHost UseWebOpenGl2D()
		{
			app.UseSceneRendering();
			return app;
		}


		public IHost StartWebRendering()
		{
			app.Services.GetRequiredService<WebRenderHost>().Start();
			return app;
		}
	}
}
