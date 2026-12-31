using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



/// <summary>
/// The value converters NGame ships. Both the engine's serializer options and
/// the contribution tools read from here use this one list.
/// </summary>
public static class DefaultJsonConverters
{
	public static IReadOnlyList<JsonConverter> All { get; } =
	[
		new TimeSpanJsonConverter(),

		new Vector2JsonConverter(),
		new Vector3JsonConverter(),
		new Vector4JsonConverter(),
		new QuaternionJsonConverter(),

		new IntVector2JsonConverter(),
		new IntVector3JsonConverter(),
		new IntVector4JsonConverter(),

		new Color32JsonConverter(),
	];
}
