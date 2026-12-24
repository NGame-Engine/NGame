using System.Text.Json.Serialization;

namespace NGame.Plugin.Font;



[JsonSerializable(typeof(FontRenderer))]
[JsonSerializable(typeof(Font))]
internal partial class FontContext : JsonSerializerContext;
