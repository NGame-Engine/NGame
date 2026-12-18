using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Assets.Storages;
using NGame.Engine;

namespace NGame.Assets.JsonConverters;



/// <summary>
/// Writes an asset that is a member of a component as an <c>$asset</c>
/// reference, and resolves such a reference through the
/// <see cref="IAssetProvider"/> when reading.
/// </summary>
public class AssetJsonConverter(
	IAssetProvider assetProvider,
	IAssetSerializerRegistry assetSerializerRegistry
) : JsonConverter<Asset>
{
	private const string DiscriminatorKey = "$asset";

	private readonly HashSet<Type> _typesToIgnore = [];


	/// <summary>
	/// Excludes <paramref name="type"/> from this converter, so that it is
	/// written as an object instead of a reference.
	/// </summary>
	public void AddTypeToIgnore(Type type) => _typesToIgnore.Add(type);


	public override bool CanConvert(Type typeToConvert) =>
		typeToConvert.IsAssignableTo(typeof(Asset)) &&
		!_typesToIgnore.Contains(typeToConvert);


	public override Asset? Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	)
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


	public override void Write(
		Utf8JsonWriter writer,
		Asset value,
		JsonSerializerOptions options
	)
	{
		var discriminator =
			assetSerializerRegistry.GetDiscriminator(value.GetType());

		writer.WriteStartObject();
		writer.WriteString(DiscriminatorKey, discriminator);
		writer.WriteString(nameof(Asset.Id), value.Id);
		writer.WriteEndObject();
	}
}
