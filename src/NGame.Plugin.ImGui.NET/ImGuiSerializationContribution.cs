using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using NGame.Serialization;

namespace NGame.Plugin.ImGui.NET;



internal sealed class ImGuiSerializationContribution : INGameSerializationContribution
{
	public IEnumerable<IJsonTypeInfoResolver> Resolvers =>
			[ImGuiComponentContext.Default];

	public IEnumerable<JsonConverter> Converters => [];
}
