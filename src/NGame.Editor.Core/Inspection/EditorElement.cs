using ErrorOr;

namespace NGame.Editor.Core.Inspection;



public enum EditorElementKind
{
	Group,
	Bool,
	Text,
	Enum,
	List,
	Json,
	AssetReference,
	Plugin,
	Unsupported,
}



public interface IValueUpdater
{
	ErrorOr<Success> SetValue(string? serializedNewValue);
}



public interface IListEditorOperations
{
	int Count { get; }

	EditorElement[] BuildEntries();

	ErrorOr<Success> SetCount(int count);

	ErrorOr<Success> Move(int fromIndex, int toIndex);
}



public sealed class EditorElement(
	Guid id,
	EditorElementKind kind,
	string label,
	string? value,
	EditorElement[] children,
	IValueUpdater? updater,
	IListEditorOperations? listEditor = null,
	Type? valueType = null,
	string[]? options = null
)
{
	public Guid Id { get; } = id;
	public EditorElementKind Kind { get; } = kind;
	public string Label { get; } = label;
	public string? Value { get; } = value;
	public EditorElement[] Children { get; } = children;
	public IValueUpdater? Updater { get; } = updater;
	public IListEditorOperations? ListEditor { get; } = listEditor;
	public Type? ValueType { get; } = valueType;
	public string[] Options { get; } = options ?? [];


	public static EditorElement Group(string label, params EditorElement[] children) =>
		new(Guid.NewGuid(), EditorElementKind.Group, label, null, children, null);


	public static EditorElement Unsupported(string label) =>
		new(Guid.NewGuid(), EditorElementKind.Unsupported, label, null, [], null);
}
