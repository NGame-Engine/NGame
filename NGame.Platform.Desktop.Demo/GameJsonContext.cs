using System.Text.Json.Serialization;

namespace NGame.Platform.Desktop.Demo;

[JsonSerializable(typeof(CameraMover))]
internal partial class GameJsonContext : JsonSerializerContext;
