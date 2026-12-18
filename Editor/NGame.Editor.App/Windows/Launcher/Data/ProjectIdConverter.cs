using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Singulink.IO;

namespace NGame.Editor.App.Windows.Launcher.Data;



public class ProjectIdConverter : JsonConverter<ProjectId>
{
	public override ProjectId Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	) =>
		new(FilePath.ParseAbsolute(reader.GetString()!));


	public override void Write(
		Utf8JsonWriter writer,
		ProjectId value,
		JsonSerializerOptions options
	) =>
		writer.WriteStringValue(value.ProjectFilePath.PathExport);
}
