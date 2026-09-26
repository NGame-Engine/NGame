using System.Text.Json.Nodes;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using NGame.Prefabs.Serializers;

namespace NGame.Engine.Tests.Prefabs.Serializers;



public class JsonMergerTests
{
	private static IJsonMerger Create() => new JsonMerger();


	[Fact]
	public void ApplyPrefabValues_SimpleValues_AreMerged()
	{
		// Arrange
		var jsonMerger = Create();

		var sceneJson =
			"""
			{
			  "valueA": "valueA"
			}
			""";

		var sceneJsonObject = JsonNode.Parse(sceneJson)!.AsObject();

		var prefabJson =
			"""
			{
			  "valueA": "valueB",
			  "valueB": "valueB"
			}
			""";
		var prefabJsonObject = JsonNode.Parse(prefabJson)!.AsObject();


		// Act
		jsonMerger.Merge(prefabJsonObject, sceneJsonObject);


		// Assert
		using var assertionScope = new AssertionScope();

		sceneJsonObject["valueA"]!.ToString().Should().Be("valueA");
		sceneJsonObject["valueB"]!.ToString().Should().Be("valueB");
	}


	[Fact]
	public void ApplyPrefabValues_NestedArray_IsMerged()
	{
		// Arrange
		var jsonMerger = Create();

		var sceneJson =
			"""
			{
			  "arrayA": [
			    {
			      "arrayItemId": "arrayItemIdA",
			      "arrayItemValue": "arrayItemValueA"
			    }
			  ]
			}
			""";

		var sceneJsonObject = JsonNode.Parse(sceneJson)!.AsObject();

		var prefabJson =
			"""
			{
			  "arrayA": [
			    {
					"arrayItemId": "arrayItemIdB",
					"arrayItemValue": "arrayItemValueB",
					"arrayItemValue2": "arrayItemValue2B"
			    }
			  ]
			}
			""";
		var prefabJsonObject = JsonNode.Parse(prefabJson)!.AsObject();


		// Act
		jsonMerger.Merge(prefabJsonObject, sceneJsonObject);


		// Assert
		using var assertionScope = new AssertionScope();

		var arrayA = sceneJsonObject["arrayA"]!.AsArray();
		arrayA.Count.Should().Be(1);

		var arrayItem = arrayA[0]!.AsObject();
		arrayItem["arrayItemId"]!.ToString().Should().Be("arrayItemIdA");
		arrayItem["arrayItemValue"]!.ToString().Should().Be("arrayItemValueA");
		arrayItem["arrayItemValue2"]!.ToString().Should().Be("arrayItemValue2B");
	}


	[Fact]
	public void ApplyPrefabValues_NestedObject_IsMerged()
	{
		// Arrange
		var jsonMerger = Create();

		var sceneJson =
			"""
			{
			  "objectA":
			    {
			      "objectId": "arrayItemIdA",
				  "objectValue": "arrayItemValueA",
				  "objectValue3": "arrayItemValue3A"
			    }
			}
			""";

		var sceneJsonObject = JsonNode.Parse(sceneJson)!.AsObject();

		var prefabJson =
			"""
			{
			  "objectA":
			    {
					"objectId": "arrayItemIdB",
					"objectValue": "arrayItemValueB",
					"objectValue2": "arrayItemValue2B"
			    }
			}
			""";
		var prefabJsonObject = JsonNode.Parse(prefabJson)!.AsObject();


		// Act
		jsonMerger.Merge(prefabJsonObject, sceneJsonObject);


		// Assert
		using var assertionScope = new AssertionScope();

		var objectA = sceneJsonObject["objectA"]?.AsObject()!;
		objectA.Should().NotBeNull();

		objectA["objectId"]!.ToString().Should().Be("arrayItemIdA");
		objectA["objectValue"]!.ToString().Should().Be("arrayItemValueA");
		objectA["objectValue2"]!.ToString().Should().Be("arrayItemValue2B");
		objectA["objectValue3"]!.ToString().Should().Be("arrayItemValue3A");
	}
}
