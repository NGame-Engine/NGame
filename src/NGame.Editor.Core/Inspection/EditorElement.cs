using ErrorOr;

namespace NGame.Editor.Core.Inspection;



public enum EditorElementKind
{
	Group,
	Bool,
	Text,
	Vector2,
	Vector3,
	Vector4,
	Json,
	AssetReference,
	Unsupported
}



public interface IValueUpdater
{
	ErrorOr<Success> SetValue(string? serializedNewValue);
}



public sealed class EditorElement(
	Guid id,
	EditorElementKind kind,
	string label,
	string? value,
	EditorElement[] children,
	IValueUpdater? updater
)
{
	public Guid Id { get; } = id;
	public EditorElementKind Kind { get; } = kind;
	public string Label { get; } = label;
	public string? Value { get; } = value;
	public EditorElement[] Children { get; } = children;
	public IValueUpdater? Updater { get; } = updater;


	public static EditorElement Group(string label, params EditorElement[] children) =>
		new(Guid.NewGuid(), EditorElementKind.Group, label, null, children, null);


	public static EditorElement Unsupported(string label) =>
		new(Guid.NewGuid(), EditorElementKind.Unsupported, label, null, [], null);
}
