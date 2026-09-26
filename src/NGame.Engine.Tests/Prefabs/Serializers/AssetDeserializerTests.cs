using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using NGame.Prefabs.Serializers;

namespace NGame.Engine.Tests.Prefabs.Serializers;



public class AssetDeserializerTests
{
	private static readonly string SceneAssetJson =
		$$"""
		  {
		    "$asset": "{{AssetAttribute.GetDiscriminator(typeof(Prefab))}}",
		    "Id": "22E989AE-06F9-4A74-854F-C54AE40CB7C0",
		    "Name": "In-Game Scene",
		    "Components": [
		    {
		      "$type": "{{ComponentAttribute.GetDiscriminator(typeof(AudioSource))}}",
		      "AudioClip": {
		        "$asset": "{{AssetAttribute.GetDiscriminator(typeof(AudioClip))}}",
		        "Id": "50BC8F40-0B79-450F-BFFB-832E6A43E457"
		      },
		      "Volume": 0.7,
		      "Loop": true,
		      "PlayOnEnable": true
		    }
		  ],
		    "Children": [
		      {
		        "Id": "5CAF80F7-1BC5-410A-BB0C-47D1E9B9A529",
		        "Name": "Music Player",
		        "Components": [
		          {
		            "$type": "{{ComponentAttribute.GetDiscriminator(typeof(AudioSource))}}",
		            "AudioClip": {
		              "$asset": "{{AssetAttribute.GetDiscriminator(typeof(AudioClip))}}",
		              "Id": "50BC8F40-0B79-450F-BFFB-832E6A43E457"
		            },
		            "Volume": 0.6,
		            "Loop": false,
		            "PlayOnEnable": true
		          }
		        ]
		      }
		    ]
		  }
		  """;


	[Fact]
	public void Deserialize_JsonString_WellDefinedPrefab()
	{
		// Arrange
		var componentSerializerCollection = new ComponentSerializerCollection();
		componentSerializerCollection.UseSerializer(
			new FunctionComponentSerializer(
				typeof(AudioSource),
				obj => JsonSerializer.Serialize(obj),
				node => node.Deserialize<AudioSource>())
		);

		var assetTypeRegistry = new ComponentSerializerCollection();

		assetTypeRegistry.UseSerializer(
			new FunctionComponentSerializer(
				typeof(Prefab),
				x => JsonSerializer.Serialize(x),
				x => x.Deserialize<Prefab>()
			)
		);

		assetTypeRegistry.UseSerializer(
			new FunctionComponentSerializer(
				typeof(Prefab),
				x => JsonSerializer.Serialize(x),
				x => x.Deserialize<Prefab>()
			)
		);


		var prefabSerializer = new PrefabSerializer(componentSerializerCollection);
		var jsonNode = JsonNode.Parse(SceneAssetJson)!;


		// Act
		var result = prefabSerializer.Deserialize(jsonNode);


		// Assert
		result.Id.Should().Be("22E989AE-06F9-4A74-854F-C54AE40CB7C0");
		result.Name.Should().Be("In-Game Scene");

		result.Components.Count.Should().Be(1);
		var prefabComponent = result.Components.First();
		prefabComponent.GetType().Should().Be<AudioSource>();
		var audioSource = (AudioSource)prefabComponent;
		audioSource.Volume.Should().Be(0.7f);
		audioSource.Loop.Should().Be(true);
		audioSource.PlayOnEnable.Should().Be(true);

		result.Children.Count.Should().Be(1);
		var child = result.Children.First();
		child.Id.Should().Be("5CAF80F7-1BC5-410A-BB0C-47D1E9B9A529");
		child.Name.Should().Be("Music Player");
		child.Components.Count.Should().Be(1);
		var childComponent = child.Components.First();
		childComponent.GetType().Should().Be<AudioSource>();
		var childAudioSource = (AudioSource)childComponent;
		childAudioSource.Volume.Should().Be(0.6f);
		childAudioSource.Loop.Should().Be(false);
		childAudioSource.PlayOnEnable.Should().Be(true);
	}
}



[JsonSerializable(typeof(AudioClip))]
internal partial class AssetDeserializerTestsContext : JsonSerializerContext;
