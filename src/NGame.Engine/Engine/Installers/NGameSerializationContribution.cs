using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using NGame.Assets.JsonConverters;
using NGame.DefaultComponents;
using NGame.Serialization;

namespace NGame.Engine;



/// <summary>
/// What the engine itself contributes to a tool that reads asset files: the
/// value converters and the metadata of the built-in types.
/// </summary>
internal sealed class NGameSerializationContribution : INGameSerializationContribution
{
	public IEnumerable<IJsonTypeInfoResolver> Resolvers =>
	[
		DefaultAssetContext.Default,
		DefaultComponentContext.Default,
	];


	public IEnumerable<JsonConverter> Converters => DefaultJsonConverters.All;
}
