using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Windows.ObjectSelector.Services;
using NGame.Editor.App.Windows.ObjectSelector.State;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectViews;
using NGame.Editor.App.Windows.ObjectSelector.Widgets.SelectedObjectViews;

namespace NGame.Editor.App.Windows.ObjectSelector;



public static class ObjectSelectorInstaller
{
	public static IHostApplicationBuilder AddObjectSelector(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<ObjectSelectorViewModel>();
		builder.Services.AddSingleton<IObjectSelectorWindow, ObjectSelectorWindowContainer>();

		builder.Services.AddSingleton<SelectedObjectViewModel>();
		builder.AddView<SelectedObjectView, SelectedObjectViewModel>();
		builder.AddView<ObjectView, ObjectViewModel>();

		builder.Services.AddSingleton<ObjectSelectionState>();
		builder.Services.AddTransient<IObjectViewModelMapper, ObjectViewModelMapper>();

		builder.Services.AddTransient<IObjectSelectorOpener, ObjectSelectorOpener>();


		builder.Services.AddTransient<ObjectSelectorInitializer>();
		builder.Services.AddTransient<SelectedObjectInitializer>();


		return builder;
	}


	public static IAvaloniaApp UseObjectSelector(this IAvaloniaApp app)
	{
		app.Services.GetRequiredService<ObjectSelectorInitializer>().Initialize();
		app.Services.GetRequiredService<SelectedObjectInitializer>().Initialize();
		return app;
	}
}
