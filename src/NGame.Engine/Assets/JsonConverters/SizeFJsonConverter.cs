using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class SizeFJsonConverter : JsonConverter<SizeF>
{
	public override SizeF Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new SizeF();

		var stringValue = reader.GetString();
		if (stringValue == null) return new SizeF();

		var parts = stringValue.Split(';');
		if (parts.Length != 2)
		{
			throw new JsonException(
				$"Expected 2 components for SizeF, got {parts.Length} in '{stringValue}'.");
		}

		var width = float.Parse(parts[0], CultureInfo.InvariantCulture);
		var height = float.Parse(parts[1], CultureInfo.InvariantCulture);
		return new SizeF(width, height);
	}


	public override void Write(Utf8JsonWriter writer, SizeF value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.Width};{value.Height}"));
}
