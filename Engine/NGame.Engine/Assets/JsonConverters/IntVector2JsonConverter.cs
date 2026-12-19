using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Assets.JsonConverters;



public class IntVector2JsonConverter : JsonConverter<IntVector2>
{
	public override IntVector2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new IntVector2();

		var stringValue = reader.GetString();
		if (stringValue == null) return new IntVector2();

		var parts = stringValue.Split(';');
		if (parts.Length != 2)
		{
			throw new JsonException(
				$"Expected 2 components for IntVector2, got {parts.Length} in '{stringValue}'.");
		}

		var x = int.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = int.Parse(parts[1], CultureInfo.InvariantCulture);
		return new IntVector2(x, y);
	}


	public override void Write(Utf8JsonWriter writer, IntVector2 value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y}"));
}
