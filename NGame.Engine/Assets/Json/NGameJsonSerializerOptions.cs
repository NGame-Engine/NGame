using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using NGame.Assets.JsonConverters;

namespace NGame.Assets;



/// <summary>
/// Two profiles over one shared resolver chain.
/// Asset files are serialized whole, while components and scripts need
/// <see cref="AssetJsonConverter"/> so that their asset members are written
/// as <c>$asset</c> references instead of nested assets.
/// </summary>
public interface INGameJsonSerializerOptions
{
	JsonSerializerOptions AssetOptions { get; }
	JsonSerializerOptions ComponentOptions { get; }


	/// <summary>
	/// The metadata used to serialize or deserialize an asset as a whole.
	/// </summary>
	/// <typeparam name="T">
	/// An asset type that is declared in a <see cref="JsonSerializerContext"/>
	/// registered through <c>AddJsonContext</c>.
	/// </typeparam>
	JsonTypeInfo<T> GetAssetTypeInfo<T>();


	/// <summary>
	/// The metadata used to serialize or deserialize a component, with asset
	/// members written as <c>$asset</c> references.
	/// </summary>
	/// <typeparam name="T">
	/// A component type that is declared in a <see cref="JsonSerializerContext"/>
	/// registered through <c>AddJsonContext</c>.
	/// </typeparam>
	JsonTypeInfo<T> GetComponentTypeInfo<T>();
}



internal sealed class NGameJsonSerializerOptions(
	IEnumerable<JsonConverter> converters,
	IEnumerable<IJsonTypeInfoResolver> resolvers
) : INGameJsonSerializerOptions
{
	private JsonSerializerOptions? _assetOptions;
	private JsonSerializerOptions? _componentOptions;


	public JsonSerializerOptions AssetOptions =>
		_assetOptions ??= Create(includeAssetReferences: false);


	public JsonSerializerOptions ComponentOptions =>
		_componentOptions ??= Create(includeAssetReferences: true);


	public JsonTypeInfo<T> GetAssetTypeInfo<T>() =>
		(JsonTypeInfo<T>)AssetOptions.GetTypeInfo(typeof(T));


	public JsonTypeInfo<T> GetComponentTypeInfo<T>() =>
		(JsonTypeInfo<T>)ComponentOptions.GetTypeInfo(typeof(T));


	private JsonSerializerOptions Create(bool includeAssetReferences)
	{
		var options = new JsonSerializerOptions();

		foreach (var converter in converters)
		{
			options.Converters.Add(converter);
		}

		if (includeAssetReferences)
		{
			options.Converters.Add(new AssetJsonConverter());
		}

		foreach (var resolver in resolvers)
		{
			options.TypeInfoResolverChain.Add(resolver);
		}

		return options;
	}
}
