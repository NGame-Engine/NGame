using ReactiveUI;

namespace NGameEditor.App.Widgets.Inspectors.CustomEditorViews;



public static class CustomEditorsDesignData
{
	public static CheckBoxEditorViewModel CheckBoxExample { get; } = new(true);


	public static TextEditorViewModel TextEditorExample { get; } = new("editable text");

	public static UnrecognizedCustomEditorViewModel UnrecognizedExample { get; } = new();

	public static StackPanelEditorViewModel StackPanelExample { get; } = new(
	[
		CheckBoxExample,
		TextEditorExample,
		UnrecognizedExample
	]);

	public static SelectableObjectEditorViewModel SelectableObjectExample { get; } =
		new(
			"📦 NGame.Assets.Example Object",
			ReactiveCommand.Create(() => { })
		);
}
