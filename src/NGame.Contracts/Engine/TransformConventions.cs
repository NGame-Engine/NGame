namespace NGame.Engine;



/// <summary>
/// The names a <see cref="Transform"/> uses in an asset file, and the key that
/// identifies the component itself.
/// </summary>
public static class TransformConventions
{
	public const string Discriminator = "NGame.Engine.Transform";

	public const string Position = nameof(Position);
	public const string EulerAngles = nameof(EulerAngles);
	public const string Scale = nameof(Scale);

	/// <summary>
	/// Not edited through the file: the parent of an entity is the place it has
	/// in the prefab tree, and this value is derived from that tree on load.
	/// </summary>
	public const string ParentId = nameof(ParentId);
}
