using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Assets.JsonConverters;



public class Color32JsonConverter : JsonConverter<Color32>
{
	public override Color32 Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	)
	{
		if (reader.TokenType == JsonTokenType.Null) return default;

		var stringValue = reader.GetString();
		if (stringValue == null) return default;

		if (!Color32.TryParse(stringValue, out var color))
		{
			throw new JsonException(
				$"Expected '#RRGGBB' or '#RRGGBBAA' for Color32, got '{stringValue}'."
			);
		}

		return color;
	}


	public override void Write(
		Utf8JsonWriter writer,
		Color32 value,
		JsonSerializerOptions options
	) =>
		writer.WriteStringValue(value.ToHexString());
}
