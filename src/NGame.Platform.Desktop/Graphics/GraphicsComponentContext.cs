using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics;



[JsonSerializable(typeof(FontRenderer))]
internal partial class GraphicsComponentContext : JsonSerializerContext;
