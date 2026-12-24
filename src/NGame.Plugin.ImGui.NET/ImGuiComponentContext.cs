using System.Text.Json.Serialization;

namespace NGame.Plugin.ImGui.NET;



[JsonSerializable(typeof(ImGuiRenderer))]
internal partial class ImGuiComponentContext : JsonSerializerContext;
