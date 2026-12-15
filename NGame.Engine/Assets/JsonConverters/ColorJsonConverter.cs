using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class ColorJsonConverter : JsonConverter<Color>
{
	private static readonly char Separator = ',';


	public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new Color();

		var stringValue = reader.GetString();
		if (stringValue == null) return new Color();

		var parts = stringValue.Split(Separator);
		if (parts.Length != 4)
		{
			throw new JsonException(
				$"Expected 4 components for Color, got {parts.Length} in '{stringValue}'.");
		}

		var alpha = byte.Parse(parts[0], CultureInfo.InvariantCulture);
		var red = byte.Parse(parts[1], CultureInfo.InvariantCulture);
		var green = byte.Parse(parts[2], CultureInfo.InvariantCulture);
		var blue = byte.Parse(parts[3], CultureInfo.InvariantCulture);
		return Color.FromArgb(alpha, red, green, blue);
	}


	public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.A}{Separator}{value.R}{Separator}{value.G}{Separator}{value.B}"));
}
