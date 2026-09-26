using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Assets.JsonConverters;



public class TimeSpanJsonConverter : JsonConverter<TimeSpan>
{
	public override TimeSpan Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	) =>
		reader.TokenType == JsonTokenType.Null
			? TimeSpan.Zero
			: new TimeSpan(reader.GetInt64());


	public override void Write(
		Utf8JsonWriter writer,
		TimeSpan value,
		JsonSerializerOptions options
	) =>
		writer.WriteNumberValue(value.Ticks);
}
