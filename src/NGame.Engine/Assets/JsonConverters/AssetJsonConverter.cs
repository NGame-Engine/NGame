using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Assets.SerializerProxies;
using NGame.Engine;

namespace NGame.Assets.JsonConverters;



public class AssetJsonConverter : JsonConverter<Asset>
{
	internal static IAssetJsonConverterImplementation Implementation = null!;


	public override bool CanConvert(Type typeToConvert) =>
		Implementation.CanConvert(typeToConvert);


	public override Asset? Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	) => Implementation.Read(ref reader);


	public override void Write(
		Utf8JsonWriter writer,
		Asset value,
		JsonSerializerOptions options
	) => Implementation.Write(writer, value);
}
