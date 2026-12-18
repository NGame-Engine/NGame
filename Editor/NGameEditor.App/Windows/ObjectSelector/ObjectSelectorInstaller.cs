using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.Inspectors.Services;
using NGameEditor.App.Windows.ObjectSelector.Services;
using NGameEditor.App.Windows.ObjectSelector.State;
using NGameEditor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;
using NGameEditor.App.Windows.ObjectSelector.Widgets.ObjectViews;
using NGameEditor.App.Windows.ObjectSelector.Widgets.SelectedObjectViews;

namespace NGameEditor.App.Windows.ObjectSelector;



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
