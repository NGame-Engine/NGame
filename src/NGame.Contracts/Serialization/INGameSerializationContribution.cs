using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace NGame.Serialization;



/// <summary>
/// The JSON metadata of one assembly. A tool that reads or writes asset files
/// collects the contributions of a project and its plugins, so values are
/// formatted exactly the way that project formats them.
/// </summary>
public interface INGameSerializationContribution
{
	/// <summary>
	/// Source generated metadata for the types this assembly declares.
	/// </summary>
	IEnumerable<IJsonTypeInfoResolver> Resolvers { get; }

	/// <summary>
	/// Value converters this assembly needs, for example the ones that write a
	/// vector as a single string.
	/// </summary>
	IEnumerable<JsonConverter> Converters { get; }
}
