using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NGame.Editor.App.Widgets.UserLayouts.Data;



public record WidgetId(string Id)
{
	public static WidgetId For<T>() => For(typeof(T));

	public static WidgetId For(Type type) => new(type.Name);
}



public class WidgetIdConverter : JsonConverter<WidgetId>
{
	public override WidgetId Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	) =>
		new(reader.GetString() ?? throw new ArgumentNullException());


	public override void Write(
		Utf8JsonWriter writer,
		WidgetId value,
		JsonSerializerOptions options
	) =>
		writer.WriteStringValue(value.Id);
}
