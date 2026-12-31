using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Assets;
using NGame.Engine;
using NGame.Rendering;

namespace NGame.Plugin.ImGui.NET;



public static class ImGuiPluginInstaller
{
	public static IHostApplicationBuilder AddImGuiNET(
			this IHostApplicationBuilder builder
	)
	{
		builder.AddJsonContext(ImGuiComponentContext.Default);

		builder.Services.AddSingleton<ImGuiUI>();
		builder.Services.AddSingleton<ImGuiRendererSystem>();
		builder.Services.AddSingleton<IRenderPass>(services =>
				services.GetRequiredService<ImGuiRendererSystem>());

		return builder;
	}


	public static IHost UseImGuiNET(this IHost app) =>
			app
					.UseAOTNGameTypesInThisAssembly()
					.UseComponentListener<ImGuiRendererSystem, ImGuiRenderer>();
}
