using FontStashSharp.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.Font;



public static class FontPluginInstaller
{
	public static IHostApplicationBuilder AddFontPlugin(
			this IHostApplicationBuilder builder
	)
	{
		builder.AddJsonContext(FontContext.Default);

		builder.Services.AddSingleton<FontTexture2DManager>();
		builder.Services.AddSingleton<ITexture2DManager>(services =>
				services.GetRequiredService<FontTexture2DManager>());
		builder.Services.AddSingleton<FontStashRenderer2>();
		builder.Services.AddSingleton<IFontRenderer>(services =>
				services.GetRequiredService<FontStashRenderer2>());
		builder.Services.AddSingleton<FontRendererSystem>();
		builder.Services.AddSingleton<IRenderPass>(services =>
				services.GetRequiredService<FontRendererSystem>());

		return builder;
	}


	public static IHost UseFontPlugin(this IHost app) =>
			app
					.UseAOTNGameTypesInThisAssembly()
					.UseComponentListener<FontRendererSystem, FontRenderer>();
}
