using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public static class CustomEditorsDesignData
{
	public static CheckBoxEditorViewModel CheckBoxExample { get; } = new(true, "Enabled");


	public static TextEditorViewModel TextEditorExample { get; } = new("editable text", "Name");

	public static UnrecognizedCustomEditorViewModel UnrecognizedExample { get; } =
		new("Unrecognized component 'Some.Component'");

	public static StackPanelEditorViewModel StackPanelExample { get; } = new(
	[
		CheckBoxExample,
		TextEditorExample,
		UnrecognizedExample,
	],
		"Transform",
		ReactiveCommand.Create(() => { })
	);

	public static SelectableObjectEditorViewModel SelectableObjectExample { get; } =
		new(
			"📦 NGame.Assets.Example Object",
			ReactiveCommand.Create(() => { }),
			"TextureAtlas"
		);
}
