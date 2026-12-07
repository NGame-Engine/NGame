using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class Vector2JsonConverter : JsonConverter<Vector2>
{
	public override Vector2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		var stringValue = reader.GetString();
		if (stringValue == null) return new Vector2();

		var parts = stringValue.Split(',', 2);
		var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = float.Parse(parts[1], CultureInfo.InvariantCulture);
		return new Vector2(x, y);
	}


	public override void Write(Utf8JsonWriter writer, Vector2 value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X},{value.Y}"));
}
