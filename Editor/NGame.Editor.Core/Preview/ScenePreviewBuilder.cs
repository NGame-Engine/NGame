using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using NGame.Engine;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Preview;



/// <summary>
/// Turns a prefab into a draw list, using the same transform and sprite
/// rectangle math the engine renders with.
/// </summary>
public sealed class ScenePreviewBuilder(
	IAssetFileIndex assets,
	ProjectTypes types,
	JsonSerializerOptions jsonOptions
)
{
	private static readonly string[] VectorComponentNames = ["X", "Y", "Z", "W"];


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
			if (component.Discriminator == BuiltInDiscriminators.SpriteRenderer)
			{
				AddSprite(component.Node, world, sprites);
			}
			else if (component.Discriminator == BuiltInDiscriminators.TileMapRenderer)
			{
				AddTiles(component.Node, world, sprites);
			}
			else if (component.Discriminator == BuiltInDiscriminators.Camera)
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
			.FirstOrDefault(x => x.Discriminator == TransformConventions.Discriminator);

		if (transform == null) return Matrix4x4.Identity;

		var node = transform.Node;

		return TransformHelper.GenerateMatrix(
			Read(node[TransformConventions.Position], Vector3.Zero),
			Read(node[TransformConventions.EulerAngles], Vector3.Zero),
			Read(node[TransformConventions.Scale], Vector3.One)
		);
	}


	private void AddSprite(JsonObject component, Matrix4x4 world, List<PreviewSprite> sprites)
	{
		var atlas = ResolveAtlas(component["TextureAtlas"]);
		if (atlas == null) return;

		var spriteName = component["SpriteName"]?.GetValue<string>() ?? "";

		var bounds = atlas.Sprites.TryGetValue(spriteName, out var sprite)
			? sprite
			: IntBox.Empty;

		var offset = Read(component["Offset"], new Vector2(0.5f, 0.5f));
		var color = ReadColor(component["Color"]);

		var (left, bottom, right, top) = GetWorldBounds(world, offset);

		sprites.Add(new PreviewSprite(
			atlas.TextureFilePath,
			left,
			bottom,
			right,
			top,
			bounds.X,
			bounds.Y,
			bounds.Width,
			bounds.Height,
			color
		));
	}


	private void AddTiles(JsonObject component, Matrix4x4 world, List<PreviewSprite> sprites)
	{
		var rectangleSizeType =
			ComponentPropertyType(BuiltInDiscriminators.TileMapRenderer, "RectangleSize");
		var tileType = ElementType(
			ComponentPropertyType(BuiltInDiscriminators.TileMapRenderer, "Tiles")
		);

		var rectangleSize = ReadIntVector(component["RectangleSize"], rectangleSizeType, 2);
		if (rectangleSize[0] <= 0 || rectangleSize[1] <= 0) return;

		foreach (var tile in component["Tiles"] as JsonArray ?? [])
		{
			if (tile is not JsonObject tileNode) continue;

			var textureFilePath = ResolveTexture(tileNode["Texture"]);
			if (textureFilePath == null) continue;

			var gridPosition = ReadIntVector(
				tileNode["GridPosition"],
				tileType?.GetProperty("GridPosition")?.PropertyType,
				2
			);
			var uvPosition = ReadIntVector(
				tileNode["UvPosition"],
				tileType?.GetProperty("UvPosition")?.PropertyType,
				2
			);

			var tileWorld =
				Matrix4x4.CreateScale(rectangleSize[0], rectangleSize[1], 1) *
				Matrix4x4.CreateTranslation(
					gridPosition[0] * rectangleSize[0],
					gridPosition[1] * rectangleSize[1],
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
				uvPosition[0],
				uvPosition[1],
				rectangleSize[0],
				rectangleSize[1],
				PreviewColor.Opaque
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

		var spriteType = ElementType(
			AssetPropertyType(BuiltInDiscriminators.TextureAtlas, "Sprites")
		);
		var boundsType = spriteType?.GetProperty("Bounds")?.PropertyType;

		var sprites = new Dictionary<string, IntBox>();
		foreach (var sprite in root["Sprites"] as JsonArray ?? [])
		{
			if (sprite is not JsonObject spriteNode) continue;

			var name = spriteNode["Name"]?.GetValue<string>();
			if (name == null) continue;

			sprites[name] = ReadBox(spriteNode["Bounds"], boundsType);
		}

		return new AtlasInfo(textureFilePath, sprites);
	}


	private string? ResolveTexture(JsonNode? reference)
	{
		var id = ReadReferenceId(reference);
		if (id == null) return null;

		return assets.TryGetById(id.Value)?.DataFilePath;
	}


	private PreviewColor ReadColor(JsonNode? node)
	{
		if (node == null) return PreviewColor.Opaque;

		var color = ReadIntVector(
			node,
			ComponentPropertyType(BuiltInDiscriminators.SpriteRenderer, "Color"),
			4
		);

		return color[3] == 0 && color[0] == 0 && color[1] == 0 && color[2] == 0
			? PreviewColor.Opaque
			: new PreviewColor(
				(byte)color[0],
				(byte)color[1],
				(byte)color[2],
				(byte)color[3]
			);
	}


	private IntBox ReadBox(JsonNode? node, Type? type)
	{
		var box = ReadIntVector(node, type, 4);
		return new IntBox(box[0], box[1], box[2], box[3]);
	}


	/// <summary>
	/// Reads an integer vector through the formats the project contributes, so
	/// the editor does not have to know how the engine writes one.
	/// </summary>
	private int[] ReadIntVector(JsonNode? node, Type? type, int count)
	{
		var components = new int[count];
		if (node == null || type == null) return components;

		try
		{
			var value = node.Deserialize(type, jsonOptions);
			if (value == null) return components;

			for (var i = 0; i < count && i < VectorComponentNames.Length; i++)
			{
				var name = VectorComponentNames[i];

				var component =
					type.GetProperty(name)?.GetValue(value) ??
					type.GetField(name)?.GetValue(value);

				if (component is int value32) components[i] = value32;
			}
		}
		catch (Exception e) when (e is JsonException or NotSupportedException)
		{
			// An unreadable value leaves the default, which shows as "no sprite".
		}

		return components;
	}


	private Type? ComponentPropertyType(string discriminator, string propertyName) =>
		types.FindComponentType(discriminator)?.Type.GetProperty(propertyName)?.PropertyType;


	private Type? AssetPropertyType(string discriminator, string propertyName) =>
		types.FindAssetType(discriminator)?.Type.GetProperty(propertyName)?.PropertyType;


	private static Type? ElementType(Type? type) =>
		type is { IsGenericType: true } ? type.GetGenericArguments()[0] : null;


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


	private sealed record IntBox(int X, int Y, int Width, int Height)
	{
		public static IntBox Empty { get; } = new(0, 0, 0, 0);
	}


	private sealed record AtlasInfo(
		string TextureFilePath,
		Dictionary<string, IntBox> Sprites
	);
}
