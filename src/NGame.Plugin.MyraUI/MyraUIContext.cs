using System.Text.Json.Serialization;

namespace NGame.Plugin.MyraUI;



[JsonSerializable(typeof(GuiRenderer))]
[JsonSerializable(typeof(GuiDefinition))]
internal partial class MyraUIContext : JsonSerializerContext;
