using System.Text.Json;
using NGame.Prefabs;
using NGame.Prefabs.StartupScenes;

namespace NGame.Engine.Tests.Prefabs.StartupScenes;



public class SceneAssetsConfigurationTests
{
	[Fact]
	public void SceneAssetsConfiguration_ExampleJson_CanBeDeserialized()
	{
		// Arrange
		const string json = """
		                    {
		                      "Scenes": [
		                        "BEF0E660-8BEB-4124-AC58-477307B54CCE",
		                        "C505053A-2998-4D73-B7D2-8633F0F90754"
		                      ],
		                      "StartScene": "BEF0E660-8BEB-4124-AC58-477307B54CCE"
		                    }
		                    """;


		// Act
		var nGameConfiguration = JsonSerializer.Deserialize<SceneAssetsConfiguration>(json)!;


		// Assert
		Assert.NotNull(nGameConfiguration.Scenes);
		Assert.Equal(2, nGameConfiguration.Scenes.Count);
		Assert.Equal(Guid.Parse("BEF0E660-8BEB-4124-AC58-477307B54CCE"), nGameConfiguration.StartScene);
	}
}
