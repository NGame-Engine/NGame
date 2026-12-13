using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using NGame.Engine;

namespace NGame.Assets;



public class AssetSerializer(
	Type type,
	Func<Asset, string> serialize,
	Func<string, Asset?> deserialize
) : IAssetSerializer
{
	[RequiresUnreferencedCode(
		"JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	[RequiresDynamicCode(
		"JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	public static AssetSerializer FromType(Type type) =>
		new(
			type,
			asset => JsonSerializer.Serialize(asset, type),
			json => (Asset?)JsonSerializer.Deserialize(json, type)
		);


	public static AssetSerializer FromJsonTypeInfo<TAsset>(
		JsonTypeInfo<TAsset> jsonTypeInfo
	) where TAsset : Asset =>
		new(
			typeof(TAsset),
			asset => JsonSerializer.Serialize(asset, jsonTypeInfo),
			json => JsonSerializer.Deserialize(json, jsonTypeInfo)
		);


	public string Serialize(Asset asset)
	{
		if (asset.GetType() == type) return serialize(asset);

		throw new ArgumentException(
			$"Expected asset of type {type.FullName}, got {asset.GetType().FullName}.",
			nameof(asset));
	}


	public Asset? Deserialize(string json) => deserialize(json);
}
