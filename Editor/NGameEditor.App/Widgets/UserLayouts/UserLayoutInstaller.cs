using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGameEditor.App.NGameAvalonia;
using NGameEditor.App.Widgets.UserLayouts.Data;
using NGameEditor.App.Widgets.UserLayouts.EditorTabViews;
using NGameEditor.App.Widgets.UserLayouts.Services;
using NGameEditor.App.Widgets.UserLayouts.UserLayoutViews;
using NGameEditor.App.Windows.SolutionEditor.Widgets.SolutionEditorWindows;

namespace NGameEditor.App.Widgets.UserLayouts;



public static class UserLayoutInstaller
{
	public static IHostApplicationBuilder AddUserLayout(this IHostApplicationBuilder builder)
	{
		builder.Services.AddTransient<IUserLayoutRepository, UserLayoutRepository>();

		builder.Services.AddSingleton<IWidgetStore, WidgetStore>();
		builder.Services.AddTransient<IUserLayoutProvider, UserLayoutProvider>();
		builder.Services.AddTransient<IUserLayoutMapper, UserLayoutMapper>();

		builder.AddView<UserLayout, UserLayoutViewModel>();
		builder.AddView<DivisionListView, DivisionListViewModel>();
		builder.AddView<DivisionView, DivisionViewModel>();

		builder.AddView<EditorTabControl, EditorTabControlViewModel>();

		return builder;
	}


	public static IAvaloniaApp UseUserLayouts(this IAvaloniaApp app)
	{
		var window = app.Services.GetRequiredService<ISolutionEditorWindow>();
		var layoutProvider = app.Services.GetRequiredService<IUserLayoutProvider>();
		window.Closing += () => layoutProvider.SaveUserLayout(
			window.ViewModel!.UserLayout,
			window.SolutionConfig!.SolutionId
		);

		return app;
	}


	public static IAvaloniaApp RegisterWidget<T>(this IAvaloniaApp app)
		where T : notnull
	{
		var content = app.Services.GetRequiredService<T>();
		var store = app.Services.GetRequiredService<IWidgetStore>();
		store.RegisterWidget(WidgetId.For<T>(), content);

		return app;
	}
}
