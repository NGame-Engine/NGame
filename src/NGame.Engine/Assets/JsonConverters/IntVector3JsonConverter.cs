using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Assets.JsonConverters;



public class IntVector3JsonConverter : JsonConverter<IntVector3>
{
	public override IntVector3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new IntVector3();

		var stringValue = reader.GetString();
		if (stringValue == null) return new IntVector3();

		var parts = stringValue.Split(';');
		if (parts.Length != 3)
		{
			throw new JsonException(
				$"Expected 3 components for IntVector3, got {parts.Length} in '{stringValue}'.");
		}

		var x = int.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = int.Parse(parts[1], CultureInfo.InvariantCulture);
		var z = int.Parse(parts[2], CultureInfo.InvariantCulture);
		return new IntVector3(x, y, z);
	}


	public override void Write(Utf8JsonWriter writer, IntVector3 value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y};{value.Z}"));
}
