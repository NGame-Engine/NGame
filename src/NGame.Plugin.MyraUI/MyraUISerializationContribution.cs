using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using NGame.Serialization;

namespace NGame.Plugin.MyraUI;



internal sealed class MyraUISerializationContribution : INGameSerializationContribution
{
	public IEnumerable<IJsonTypeInfoResolver> Resolvers =>
			[MyraUIContext.Default];

	public IEnumerable<JsonConverter> Converters => [];
}
