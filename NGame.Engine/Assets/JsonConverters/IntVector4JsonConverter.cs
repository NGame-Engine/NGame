using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Assets.JsonConverters;



public class IntVector4JsonConverter : JsonConverter<IntVector4>
{
	public override IntVector4 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new IntVector4();

		var stringValue = reader.GetString();
		if (stringValue == null) return new IntVector4();

		var parts = stringValue.Split(';');
		if (parts.Length != 4)
		{
			throw new JsonException(
				$"Expected 4 components for IntVector4, got {parts.Length} in '{stringValue}'.");
		}

		var x = int.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = int.Parse(parts[1], CultureInfo.InvariantCulture);
		var z = int.Parse(parts[2], CultureInfo.InvariantCulture);
		var w = int.Parse(parts[3], CultureInfo.InvariantCulture);
		return new IntVector4(x, y, z, w);
	}


	public override void Write(Utf8JsonWriter writer, IntVector4 value, JsonSerializerOptions options) =>
		writer.WriteStringValue(
			FormattableString.Invariant($"{value.X};{value.Y};{value.Z};{value.W}")
		);
}
