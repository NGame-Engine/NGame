using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class RectangleFJsonConverter : JsonConverter<RectangleF>
{
	public override RectangleF Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new RectangleF();

		var stringValue = reader.GetString();
		if (stringValue == null) return new RectangleF();

		var parts = stringValue.Split(';');
		if (parts.Length != 4)
		{
			throw new JsonException(
				$"Expected 4 components for RectangleF, got {parts.Length} in '{stringValue}'.");
		}

		var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = float.Parse(parts[1], CultureInfo.InvariantCulture);
		var width = float.Parse(parts[2], CultureInfo.InvariantCulture);
		var height = float.Parse(parts[3], CultureInfo.InvariantCulture);
		return new RectangleF(x, y, width, height);
	}


	public override void Write(Utf8JsonWriter writer, RectangleF value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y};{value.Width};{value.Height}"));
}
