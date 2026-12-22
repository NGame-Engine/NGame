using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public static class CustomEditorsDesignData
{
	public static CheckBoxEditorViewModel CheckBoxExample { get; } = new(true, "Enabled");


	public static TextEditorViewModel TextEditorExample { get; } = new("editable text", "Name");

	public static Vector2EditorViewModel Vector2Example { get; } = new("1", "2", "Offset");

	public static Vector3EditorViewModel Vector3Example { get; } = new("1", "2", "3", "Position");

	public static Vector4EditorViewModel Vector4Example { get; } = new("1", "2", "3", "4", "Color");

	public static UnrecognizedCustomEditorViewModel UnrecognizedExample { get; } =
		new("Unrecognized component 'Some.Component'");

	public static StackPanelEditorViewModel StackPanelExample { get; } = new(
	[
		CheckBoxExample,
		TextEditorExample,
		UnrecognizedExample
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
