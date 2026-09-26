using System.Text.Json.Serialization;
using NGame.Assets.JsonConverters;
using NGame.Engine;

namespace NGame.DefaultComponents;



[
	JsonSourceGenerationOptions(
		Converters =
		[
			typeof(TimeSpanJsonConverter),
			typeof(Vector2JsonConverter),
			typeof(Vector3JsonConverter),
			typeof(QuaternionJsonConverter),
			typeof(ColorJsonConverter),
			typeof(PointFJsonConverter),
			typeof(PointJsonConverter),
			typeof(RectangleFJsonConverter),
			typeof(RectangleJsonConverter),
			typeof(SizeFJsonConverter),
			typeof(SizeJsonConverter),
			typeof(AssetJsonConverter)
		]
	)
]
[JsonSerializable(typeof(Transform))]
[JsonSerializable(typeof(TransformChild))]
[JsonSerializable(typeof(Camera))]
[JsonSerializable(typeof(GuiRenderer))]
[JsonSerializable(typeof(SpriteRenderer))]
[JsonSerializable(typeof(TileMapRenderer))]
internal partial class DefaultComponentContext : JsonSerializerContext;
