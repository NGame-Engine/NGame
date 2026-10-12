using FontStashSharp;
using FontStashSharp.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Gui;

namespace NGame.Platform.Desktop.Graphics.Texts;



public static class TextInstaller
{
	public static IHostApplicationBuilder AddText(
		this IHostApplicationBuilder builder
	)
	{
		builder.Services.AddSingleton<TextSystem>();
		builder.Services.AddFactory<IFontRenderer, FontRendererFactory>();
		builder.Services.AddSingleton<ITexture2DManager, Texture2DManager>();
		builder.Services.AddSingleton<ITextShapingInfoProvider, FontSystem>();


		return builder;
	}


	public static IHost UseText(this IHost app)
	{
		return app
			.UseComponentSerializer(GraphicsComponentContext.Default.FontRenderer)
			.UseSystem<TextSystem, FontRenderer>()
			.BeforeViewDestroyed<TextSystem>(x => x.Destroy())
			.BeforeViewDestroyed<IFontRenderer>(x => x.Destroy());
	}
}
