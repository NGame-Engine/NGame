using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Assets.Storages;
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
	IAssetProvider assetProvider,
	IAssetSerializerRegistry assetSerializerRegistry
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
		var rootElement = doc.RootElement;
		if (rootElement.ValueKind == JsonValueKind.Null) return null;

		var json = rootElement.GetRawText();

		if (!rootElement.TryGetProperty(DiscriminatorKey, out var discriminatorValue))
		{
			throw new InvalidOperationException(
				$"No $asset discriminator in JSON: {json}");
		}

		var discriminator =
			discriminatorValue.GetString()
			?? throw new InvalidOperationException(
				$"Null $asset discriminator in JSON: {json}");

		var assetId =
			rootElement
				.TryGetProperty(nameof(Asset.Id), out var idValue)
				? idValue.GetGuid()
				: throw new InvalidOperationException($"No Id in JSON: {json}");

		return assetProvider.GetAsset(discriminator, assetId);
	}


	public void Write(Utf8JsonWriter writer, Asset value)
	{
		var discriminator =
			assetSerializerRegistry.GetDiscriminator(value.GetType());
		writer.WriteStartObject();
		writer.WriteString(DiscriminatorKey, discriminator);
		writer.WriteString(nameof(Asset.Id), value.Id);
		writer.WriteEndObject();
	}
}



[JsonSerializable(typeof(Asset))]
internal partial class JsonContext : JsonSerializerContext;
