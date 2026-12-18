using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using NGame.Engine;
using NGameEditor.Core.Assets;
using NGameEditor.Core.Prefabs;

namespace NGameEditor.Core.Preview;



/// <summary>
/// Turns a prefab into a draw list, using the same transform and sprite
/// rectangle math the engine renders with.
/// </summary>
public sealed class ScenePreviewBuilder(
	IAssetFileIndex assets,
	JsonSerializerOptions jsonOptions
)
{
	private static readonly string TransformDiscriminator =
		ComponentAttribute.GetDiscriminator(typeof(Transform));

	private static readonly string SpriteDiscriminator =
		ComponentAttribute.GetDiscriminator(typeof(SpriteRenderer));

	private static readonly string TileMapDiscriminator =
		ComponentAttribute.GetDiscriminator(typeof(TileMapRenderer));

	private static readonly string CameraDiscriminator =
		ComponentAttribute.GetDiscriminator(typeof(Camera));


	public ScenePreview Build(PrefabDocument document)
	{
		var sprites = new List<PreviewSprite>();
		var camera = new CameraInfo(0, 0, 20);

		foreach (var entity in document.Entities)
		{
			Visit(entity, Matrix4x4.Identity, sprites, ref camera);
		}

		return new ScenePreview(sprites, camera.X, camera.Y, camera.ViewWidth);
	}


	private void Visit(
		PrefabEntity entity,
		Matrix4x4 parentWorld,
		List<PreviewSprite> sprites,
		ref CameraInfo camera
	)
	{
		var world = ReadLocalMatrix(entity) * parentWorld;

		foreach (var component in entity.Components)
		{
			if (component.Discriminator == SpriteDiscriminator)
			{
				AddSprite(component.Node, world, sprites);
			}
			else if (component.Discriminator == TileMapDiscriminator)
			{
				AddTiles(component.Node, world, sprites);
			}
			else if (component.Discriminator == CameraDiscriminator)
			{
				camera = ReadCamera(component.Node, world);
			}
		}

		foreach (var child in entity.Children)
		{
			Visit(child, world, sprites, ref camera);
		}
	}


	private Matrix4x4 ReadLocalMatrix(PrefabEntity entity)
	{
		var transform = entity.Components
			.FirstOrDefault(x => x.Discriminator == TransformDiscriminator);

		if (transform == null) return Matrix4x4.Identity;

		var node = transform.Node;

		return TransformHelper.GenerateMatrix(
			Read(node["Position"], Vector3.Zero),
			Read(node["EulerAngles"], Vector3.Zero),
			Read(node["Scale"], Vector3.One)
		);
	}


	private void AddSprite(JsonObject component, Matrix4x4 world, List<PreviewSprite> sprites)
	{
		var atlas = ResolveAtlas(component["TextureAtlas"]);
		if (atlas == null) return;

		var spriteName = component["SpriteName"]?.GetValue<string>() ?? "";

		// A zero size tells the viewer to use the whole texture.
		var bounds = atlas.Sprites.TryGetValue(spriteName, out var sprite)
			? sprite
			: IntVector4.Zero;

		var offset = Read(component["Offset"], new Vector2(0.5f, 0.5f));
		var color = Read(component["Color"], new IntVector4(255));

		var (left, bottom, right, top) = GetWorldBounds(world, offset);

		sprites.Add(new PreviewSprite(
			atlas.TextureFilePath,
			left,
			bottom,
			right,
			top,
			bounds.X,
			bounds.Y,
			bounds.Z,
			bounds.W,
			color
		));
	}


	private void AddTiles(JsonObject component, Matrix4x4 world, List<PreviewSprite> sprites)
	{
		var rectangleSize = Read(component["RectangleSize"], IntVector2.One);
		if (rectangleSize.X <= 0 || rectangleSize.Y <= 0) return;

		foreach (var tile in component["Tiles"] as JsonArray ?? [])
		{
			if (tile is not JsonObject tileNode) continue;

			var textureFilePath = ResolveTexture(tileNode["Texture"]);
			if (textureFilePath == null) continue;

			var gridPosition = Read(tileNode["GridPosition"], IntVector2.Zero);
			var uvPosition = Read(tileNode["UvPosition"], IntVector2.Zero);

			var tileWorld =
				Matrix4x4.CreateScale(rectangleSize.X, rectangleSize.Y, 1) *
				Matrix4x4.CreateTranslation(
					gridPosition.X * rectangleSize.X,
					gridPosition.Y * rectangleSize.Y,
					0
				) *
				world;

			var (left, bottom, right, top) =
				GetWorldBounds(tileWorld, new Vector2(0.5f, 0.5f));

			sprites.Add(new PreviewSprite(
				textureFilePath,
				left,
				bottom,
				right,
				top,
				uvPosition.X,
				uvPosition.Y,
				rectangleSize.X,
				rectangleSize.Y,
				new IntVector4(255)
			));
		}
	}


	private CameraInfo ReadCamera(JsonObject component, Matrix4x4 world) =>
		new(world.M41, world.M42, Read(component["OrthographicSize"], 20f));


	private AtlasInfo? ResolveAtlas(JsonNode? reference)
	{
		var id = ReadReferenceId(reference);
		if (id == null) return null;

		var file = assets.TryGetById(id.Value);
		if (file == null) return null;

		var root = JsonNode.Parse(File.ReadAllText(file.FilePath)) as JsonObject;
		if (root == null) return null;

		var textureFilePath = ResolveTexture(root["Texture"]);
		if (textureFilePath == null) return null;

		var sprites = new Dictionary<string, IntVector4>();
		foreach (var sprite in root["Sprites"] as JsonArray ?? [])
		{
			if (sprite is not JsonObject spriteNode) continue;

			var name = spriteNode["Name"]?.GetValue<string>();
			if (name == null) continue;

			sprites[name] = Read(spriteNode["Bounds"], IntVector4.Zero);
		}

		return new AtlasInfo(textureFilePath, sprites);
	}


	private string? ResolveTexture(JsonNode? reference)
	{
		var id = ReadReferenceId(reference);
		if (id == null) return null;

		return assets.TryGetById(id.Value)?.DataFilePath;
	}


	private static Guid? ReadReferenceId(JsonNode? reference) =>
		reference is JsonObject node &&
		node["Id"] is JsonValue value &&
		value.TryGetValue<string>(out var text) &&
		Guid.TryParse(text, out var id)
			? id
			: null;


	private static (float Left, float Bottom, float Right, float Top) GetWorldBounds(
		Matrix4x4 m,
		Vector2 offset
	)
	{
		var cx = 0.5f - offset.X;
		var cy = 0.5f - offset.Y;

		var centerX = (cx * m.M11) + (cy * m.M21) + m.M41;
		var centerY = (cx * m.M12) + (cy * m.M22) + m.M42;

		var halfX = 0.5f * (MathF.Abs(m.M11) + MathF.Abs(m.M21));
		var halfY = 0.5f * (MathF.Abs(m.M12) + MathF.Abs(m.M22));

		return (centerX - halfX, centerY - halfY, centerX + halfX, centerY + halfY);
	}


	private T Read<T>(JsonNode? node, T fallback) =>
		node == null ? fallback : node.Deserialize<T>(jsonOptions) ?? fallback;


	private sealed record CameraInfo(float X, float Y, float ViewWidth);


	private sealed record AtlasInfo(
		string TextureFilePath,
		Dictionary<string, IntVector4> Sprites
	);
}
