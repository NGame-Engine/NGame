using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Assets.SerializerProxies;



public interface IAssetJsonConverterImplementation
{
	void AddTypeToIgnore(Type type);
	bool CanConvert(Type typeToConvert);
	Asset? Read(ref Utf8JsonReader reader);
	void Write(Utf8JsonWriter writer, Asset value);
}



internal sealed class AssetJsonConverterImplementation(
	IAssetProvider assetProvider
) : IAssetJsonConverterImplementation
{
	private const string DiscriminatorKey = "$asset";

	private readonly HashSet<Type> _typesToIgnore = [];


	public void AddTypeToIgnore(Type type) =>
		_typesToIgnore.Add(type);


	public bool CanConvert(Type typeToConvert) =>
		typeToConvert.IsAssignableTo(typeof(Asset)) &&
		!_typesToIgnore.Contains(typeToConvert);


	public Asset? Read(ref Utf8JsonReader reader)
	{
		using var doc = JsonDocument.ParseValue(ref reader);
		if (doc.RootElement.ValueKind == JsonValueKind.Null) return null;

		var json = doc.RootElement.GetRawText();
		
		// todo split this up 
		var discriminator =
			doc
				.RootElement
				.TryGetProperty(DiscriminatorKey, out var discriminatorValue)
				? discriminatorValue.GetString()?? throw new InvalidOperationException(
					$"Null $asset discriminator in JSON: {json}")
				: throw new InvalidOperationException(
					$"No $asset discriminator in JSON: {json}");

		var assetId =
			doc
				.RootElement
				.TryGetProperty(nameof(Asset.Id), out var idValue)
				? idValue.GetGuid()
				: throw new InvalidOperationException($"No Id in JSON: {json}");

		return assetProvider.GetAsset(discriminator, assetId);
	}


	public void Write(Utf8JsonWriter writer, Asset value)
	{
		var json = JsonSerializer.Serialize(value, JsonContext.Default.Asset);
		writer.WriteStringValue(json);
	}
}



[JsonSerializable(typeof(Asset))]
internal partial class JsonContext : JsonSerializerContext;
