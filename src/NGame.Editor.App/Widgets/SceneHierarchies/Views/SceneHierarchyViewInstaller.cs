using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.UserLayouts;

namespace NGame.Editor.App.Widgets.SceneHierarchies.Views;



public static class SceneHierarchyViewInstaller
{
	public static IHostApplicationBuilder AddSceneHierarchyView(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<HierarchyViewModel>();
		builder.AddView<HierarchyView, HierarchyViewModel>();

		builder.Services.AddTransient<IEntityNodeViewModelMapper, EntityNodeViewModelMapper>();
		builder.Services.AddTransient<IEntityCreator, EntityCreator>();
		builder.Services.AddTransient<IAddComponentMenuEntryFactory, AddComponentMenuEntryFactory>();

		builder.Services.AddTransient<HierarchyViewInitializer>();

		return builder;
	}


	public static IAvaloniaApp UseSceneHierarchyView(this IAvaloniaApp app)
	{
		app.RegisterWidget<HierarchyViewModel>();
		app.Services.GetRequiredService<HierarchyViewInitializer>().Initialize();
		return app;
	}
}
