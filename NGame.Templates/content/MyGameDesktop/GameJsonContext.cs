using System.Text.Json.Serialization;

namespace MyGameDesktop;

[JsonSerializable(typeof(CameraMover))]
internal partial class GameJsonContext : JsonSerializerContext;