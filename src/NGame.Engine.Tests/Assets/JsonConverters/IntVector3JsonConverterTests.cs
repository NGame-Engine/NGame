using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class IntVector3JsonConverterTests
{
	private class TestObject
	{
		public IntVector3 Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new IntVector3JsonConverter() },
		};

		var json = """{"Position":null}""";
		IntVector3 expectedResult = default;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Position = new IntVector3(1, -2, 3) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new IntVector3JsonConverter() },
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.X.Should().Be(1);
		result.Position.Y.Should().Be(-2);
		result.Position.Z.Should().Be(3);
	}
}
