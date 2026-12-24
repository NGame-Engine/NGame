namespace NGame.Engine;



/// <summary>
/// Discriminators of the types NGame ships. They are part of the file format: a
/// saved scene names its components and referenced assets with them.
/// </summary>
public static class BuiltInDiscriminators
{
	public const string Camera = "NGame.Engine.Camera";
	public const string RenderLayer = "NGame.Engine.RenderLayer";
	public const string SpriteRenderer = "NGame.Engine.SpriteRenderer";
	public const string TileMapRenderer = "NGame.Engine.TileMapRenderer";

	public const string Texture = "NGame.Engine.Texture";
	public const string TextureAtlas = "NGame.Engine.TextureAtlas";
	public const string Palette = "NGame.Engine.Palette";
}
