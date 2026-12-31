using Avalonia.Controls;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public class PluginEditorViewModel(Control view, string label) : CustomEditorViewModel(label)
{
	public Control View { get; } = view;


	public override void Dispose()
	{
		if (View is IDisposable disposable) disposable.Dispose();
		base.Dispose();
	}
}
