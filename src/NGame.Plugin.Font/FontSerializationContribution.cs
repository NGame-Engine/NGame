using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using NGame.Serialization;

namespace NGame.Plugin.Font;



internal sealed class FontSerializationContribution : INGameSerializationContribution
{
	public IEnumerable<IJsonTypeInfoResolver> Resolvers => [FontContext.Default];

	public IEnumerable<JsonConverter> Converters => [];
}
