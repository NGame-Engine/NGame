using System.Text.Json.Serialization;
using NGame.Assets.JsonConverters;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics;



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
[JsonSerializable(typeof(FontRenderer))]
[JsonSerializable(typeof(GuiRenderer))]
internal partial class GraphicsComponentContext : JsonSerializerContext;
