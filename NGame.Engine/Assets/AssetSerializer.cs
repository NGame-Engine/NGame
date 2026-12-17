using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using NGame.Engine;

namespace NGame.Assets;



public class AssetSerializer(
	Type type,
	Func<Asset, string> serialize,
	Func<byte[], Asset?> deserialize
) : IAssetSerializer
{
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


	public Asset? Deserialize(byte[] json) => deserialize(json);
}
