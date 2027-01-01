using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class Vector3JsonConverter : JsonConverter<Vector3>
{
	public override Vector3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new Vector3();

		var stringValue = reader.GetString();
		if (stringValue == null) return new Vector3();

		var parts = stringValue.Split(';');
		if (parts.Length != 3)
		{
			throw new JsonException(
				$"Expected 3 components for Vector3, got {parts.Length} in '{stringValue}'.");
		}

		var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = float.Parse(parts[1], CultureInfo.InvariantCulture);
		var z = float.Parse(parts[2], CultureInfo.InvariantCulture);
		return new Vector3(x, y, z);
	}


	public override void Write(Utf8JsonWriter writer, Vector3 value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y};{value.Z}"));
}
