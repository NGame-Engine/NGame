using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Widgets.SceneRenderers.Views;
using NGameEditor.App.Widgets.UserLayouts;

namespace NGameEditor.App.Widgets.SceneRenderers;



public static class SceneRendererInstaller
{
	public static IHostApplicationBuilder AddSceneRenderer(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<SceneRenderViewModel>();
		builder.AddView<SceneRenderView, SceneRenderViewModel>();

		builder.Services.AddSingleton<ISceneViewUpdater, SceneViewUpdater>();


		builder.Services.AddTransient<SceneRenderViewInitializer>();

		return builder;
	}


	public static IAvaloniaApp UseSceneRenderer(this IAvaloniaApp app)
	{
		app.RegisterWidget<SceneRenderViewModel>();
		app.Services.GetRequiredService<SceneRenderViewInitializer>().Initialize();

		return app;
	}
}
