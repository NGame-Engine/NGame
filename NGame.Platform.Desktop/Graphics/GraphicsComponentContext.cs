using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics;



[JsonSerializable(typeof(FontRenderer))]
[JsonSerializable(typeof(GuiRenderer))]
internal partial class GraphicsComponentContext : JsonSerializerContext;
