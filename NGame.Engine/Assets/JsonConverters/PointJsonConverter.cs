using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class PointJsonConverter : JsonConverter<Point>
{
	public override Point Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new Point();

		var stringValue = reader.GetString();
		if (stringValue == null) return new Point();

		var parts = stringValue.Split(';');
		if (parts.Length != 2)
		{
			throw new JsonException(
				$"Expected 2 components for Point, got {parts.Length} in '{stringValue}'.");
		}

		var x = int.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = int.Parse(parts[1], CultureInfo.InvariantCulture);
		return new Point(x, y);
	}


	public override void Write(Utf8JsonWriter writer, Point value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y}"));
}
