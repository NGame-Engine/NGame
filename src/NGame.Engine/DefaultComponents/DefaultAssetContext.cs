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
			typeof(SizeJsonConverter)
		]
	)
]
[JsonSerializable(typeof(AudioClip))]
[JsonSerializable(typeof(Texture))]
internal partial class DefaultAssetContext : JsonSerializerContext;
