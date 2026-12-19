using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Singulink.IO;

namespace NGame.Editor.App.Windows.Launcher.Data;



public class SolutionIdConverter : JsonConverter<SolutionId>
{
	public override SolutionId Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	) =>
		new(FilePath.ParseAbsolute(reader.GetString()!));


	public override void Write(
		Utf8JsonWriter writer,
		SolutionId value,
		JsonSerializerOptions options
	) =>
		writer.WriteStringValue(value.SolutionFilePath.PathExport);
}
