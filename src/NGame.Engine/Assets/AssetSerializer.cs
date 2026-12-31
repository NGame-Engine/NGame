using System.Diagnostics.CodeAnalysis;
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
	/// <summary>
	/// Creates a serializer that resolves the JSON metadata of <paramref name="type"/>
	/// at runtime. Not compatible with trimming or native AOT.
	/// </summary>
	[RequiresUnreferencedCode("Not trimming compatible.")]
	[RequiresDynamicCode("Not trimming compatible.")]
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


	public Asset? Deserialize(byte[] json) => deserialize(json);
}
