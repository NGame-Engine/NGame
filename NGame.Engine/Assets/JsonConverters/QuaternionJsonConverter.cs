using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class QuaternionJsonConverter : JsonConverter<Quaternion>
{
	public override Quaternion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return new Quaternion();

		var stringValue = reader.GetString();
		if (stringValue == null) return new Quaternion();

		var parts = stringValue.Split(';');
		if (parts.Length != 4)
		{
			throw new JsonException(
				$"Expected 4 components for Quaternion, got {parts.Length} in '{stringValue}'.");
		}

		var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
		var y = float.Parse(parts[1], CultureInfo.InvariantCulture);
		var z = float.Parse(parts[2], CultureInfo.InvariantCulture);
		var w = float.Parse(parts[3], CultureInfo.InvariantCulture);
		return new Quaternion(x, y, z, w);
	}


	public override void Write(Utf8JsonWriter writer, Quaternion value, JsonSerializerOptions options) =>
		writer.WriteStringValue(FormattableString.Invariant($"{value.X};{value.Y};{value.Z};{value.W}"));
}
