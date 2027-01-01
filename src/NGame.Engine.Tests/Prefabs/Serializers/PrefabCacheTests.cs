using System.Text.Json.Nodes;
using AwesomeAssertions;
using NGame.Prefabs.Serializers;

namespace NGame.Engine.Tests.Prefabs.Serializers;



public class PrefabCacheTests
{
	[Fact]
	public void HasPrefab_NotAdded_ReturnsFalse()
	{
		// Arrange
		var prefabCache = new PrefabCache();
		var id = Guid.NewGuid();

		// Act
		var result = prefabCache.HasPrefab(id);

		// Assert
		result.Should().BeFalse();
	}


	[Fact]
	public void HasPrefab_Added_ReturnsTrue()
	{
		// Arrange
		var prefabCache = new PrefabCache();
		var id = Guid.NewGuid();
		var jsonNode = JsonNode.Parse("{}")!;
		prefabCache.AddPrefab(id, jsonNode);

		// Act
		var result = prefabCache.HasPrefab(id);

		// Assert
		result.Should().BeTrue();
	}


	[Fact]
	public void GetPrefab_Added_ReturnsCachedNode()
	{
		// Arrange
		var prefabCache = new PrefabCache();
		var id = Guid.NewGuid();
		var jsonNode = JsonNode.Parse("{\"key\": \"value\"}")!;
		prefabCache.AddPrefab(id, jsonNode);

		// Act
		var result = prefabCache.GetPrefab(id);

		// Assert
		result.Should().BeSameAs(jsonNode);
	}


	[Fact]
	public void GetPrefab_NotAdded_ThrowsKeyNotFoundException()
	{
		// Arrange
		var prefabCache = new PrefabCache();
		var id = Guid.NewGuid();

		// Act
		var action = () => prefabCache.GetPrefab(id);

		// Assert
		action.Should().Throw<KeyNotFoundException>();
	}


	[Fact]
	public void AddPrefab_AlreadyExists_ReplacesCachedNode()
	{
		// Arrange
		var prefabCache = new PrefabCache();
		var id = Guid.NewGuid();
		var jsonNode1 = JsonNode.Parse("{}")!;
		var jsonNode2 = JsonNode.Parse("{\"second\": true}")!;
		prefabCache.AddPrefab(id, jsonNode1);

		// Act
		prefabCache.AddPrefab(id, jsonNode2);

		// Assert
		prefabCache.GetPrefab(id).Should().BeSameAs(jsonNode2);
	}
}
