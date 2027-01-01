namespace NGame.Editor.Core.Documents;



public enum DocumentChangeKind
{
	Asset,
	Value,
	EntityStructure,
	ComponentStructure,
}



public sealed record DocumentChange(
	DocumentChangeKind Kind,
	Guid? EntityId = null,
	Guid? ParentEntityId = null
)
{
	public static DocumentChange AssetRoot { get; } =
		new(DocumentChangeKind.Asset);


	public static DocumentChange Value(Guid? entityId) =>
		new(DocumentChangeKind.Value, entityId);


	public static DocumentChange EntityStructure(
		Guid? parentEntityId,
		Guid? entityId = null
	) =>
		new(DocumentChangeKind.EntityStructure, entityId, parentEntityId);


	public static DocumentChange ComponentStructure(Guid entityId) =>
		new(DocumentChangeKind.ComponentStructure, entityId);
}
