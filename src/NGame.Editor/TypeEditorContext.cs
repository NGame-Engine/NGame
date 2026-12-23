namespace NGame.Editor;



/// <summary>
/// Describes the edited value a plugin view is created for.
/// </summary>
public sealed class TypeEditorContext(
	Type valueType,
	string label,
	IEditorValueSite value
)
{
	/// <summary>
	/// The CLR type of the edited value.
	/// </summary>
	public Type ValueType { get; } = valueType;


	/// <summary>
	/// The property or entry label the editor would normally show.
	/// </summary>
	public string Label { get; } = label;


	/// <summary>
	/// Reads and writes the JSON value represented by this editor.
	/// </summary>
	public IEditorValueSite Value { get; } = value;
}
