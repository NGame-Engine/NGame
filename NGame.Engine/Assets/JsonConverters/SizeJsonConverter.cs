using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class SizeJsonConverter : JsonConverter<Size>
{
	public override Size Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new Size();

		var stringValue = reader.GetString();
		if (stringValue == null) return new Size();

		var parts = stringValue.Split(';');
		if (parts.Length != 2)
		{
			throw new JsonException(
				$"Expected 2 components for Size, got {parts.Length} in '{stringValue}'.");
		}

		var width = int.Parse(parts[0], CultureInfo.InvariantCulture);
		var height = int.Parse(parts[1], CultureInfo.InvariantCulture);
		return new Size(width, height);
	}


	public override void Write(Utf8JsonWriter writer, Size value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.Width};{value.Height}"));
}
