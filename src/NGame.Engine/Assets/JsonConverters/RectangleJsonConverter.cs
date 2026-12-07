using System.Drawing;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class RectangleJsonConverter : JsonConverter<Rectangle>
{
	public override Rectangle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		var stringValue = reader.GetString();
		if (stringValue == null) return new Rectangle();

		var parts = stringValue.Split(';', 4);
		var x = int.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = int.Parse(parts[1], CultureInfo.InvariantCulture);
		var width = int.Parse(parts[2], CultureInfo.InvariantCulture);
		var height = int.Parse(parts[3], CultureInfo.InvariantCulture);
		return new Rectangle(x, y, width, height);
	}


	public override void Write(Utf8JsonWriter writer, Rectangle value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y};{value.Width};{value.Height}"));
}
