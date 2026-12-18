using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Widgets.UserLayouts;

namespace NGameEditor.App.Widgets.SceneHierarchies.Views;



public static class SceneHierarchyViewInstaller
{
	public static IHostApplicationBuilder AddSceneHierarchyView(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<HierarchyViewModel>();
		builder.AddView<HierarchyView, HierarchyViewModel>();

		builder.Services.AddTransient<IEntityNodeViewModelMapper, EntityNodeViewModelMapper>();
		builder.Services.AddTransient<IEntityCreator, EntityCreator>();
		builder.Services.AddTransient<IAddComponentMenuEntryFactory, AddComponentMenuEntryFactory>();
		builder.Services.AddTransient<IEntityStateMapper, EntityStateMapper>();
		builder.Services.AddTransient<IComponentStateMapper, ComponentStateMapper>();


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
