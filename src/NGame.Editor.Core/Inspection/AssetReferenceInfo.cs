namespace NGame.Editor.Core.Inspection;



public sealed class AssetReferenceInfo
{
	public required string Discriminator { get; init; }
	public string TypeName { get; init; } = "";
	public Guid? Id { get; init; }
	public string? FilePath { get; init; }
}
