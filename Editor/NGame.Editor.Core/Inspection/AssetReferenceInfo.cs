namespace NGame.Editor.Core.Inspection;



/// <summary>
/// The asset an asset-typed property points at, as the inspector shows it.
/// </summary>
public sealed class AssetReferenceInfo
{
	public required string Discriminator { get; init; }
	public string TypeName { get; init; } = "";
	public Guid? Id { get; init; }
	public string? FilePath { get; init; }
}
