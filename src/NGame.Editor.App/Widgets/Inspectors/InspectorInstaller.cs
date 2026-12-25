using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Editor;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.FileBrowsers.Services;
using NGame.Editor.App.Widgets.Inspectors.ColorPicker;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.InspectorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.UserLayouts;

namespace NGame.Editor.App.Widgets.Inspectors;



public static class InspectorInstaller
{
	public static IHostApplicationBuilder AddInspector(this IHostApplicationBuilder builder)
	{
		builder.Services.AddSingleton<InspectorViewModel>();
		builder.AddView<InspectorView, InspectorViewModel>();

		builder.Services.AddTransient<IEditorElementMapper, EditorElementMapper>();
		builder.Services.AddTransient<IInspectorComponentViewModelMapper, InspectorComponentViewModelMapper>();
		builder.Services.AddTransient<IAssetInspectorMapper, AssetInspectorMapper>();
		builder.Services.AddSingleton<IColorPicker, ColorPickerService>();


		builder.AddView<CheckBoxEditorView, CheckBoxEditorViewModel>();
		builder.AddView<EnumEditorView, EnumEditorViewModel>();
		builder.AddView<ListEditorView, ListEditorViewModel>();
		builder.AddView<PluginEditorView, PluginEditorViewModel>();
		builder.AddView<SelectableObjectEditorView, SelectableObjectEditorViewModel>();
		builder.AddView<StackPanelEditorView, StackPanelEditorViewModel>();
		builder.AddView<TextEditorView, TextEditorViewModel>();
		builder.AddView<UnrecognizedComponentEditorView, UnrecognizedCustomEditorViewModel>();

		builder.Services.AddTransient<InspectorViewModelInitializer>();

		return builder;
	}


	public static IAvaloniaApp UseInspector(this IAvaloniaApp app)
	{
		app.RegisterWidget<InspectorViewModel>();
		app.Services.GetRequiredService<InspectorViewModelInitializer>().Initialize();
		return app;
	}
}
