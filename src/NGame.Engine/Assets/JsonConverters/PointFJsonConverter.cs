using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class PointFJsonConverter : JsonConverter<PointF>
{
	public override PointF Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new PointF();

		var stringValue = reader.GetString();
		if (stringValue == null) return new PointF();

		var parts = stringValue.Split(';');
		if (parts.Length != 2)
		{
			throw new JsonException(
				$"Expected 2 components for PointF, got {parts.Length} in '{stringValue}'.");
		}

		var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = float.Parse(parts[1], CultureInfo.InvariantCulture);
		return new PointF(x, y);
	}


	public override void Write(Utf8JsonWriter writer, PointF value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y}"));
}
