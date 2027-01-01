using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class IntVector4JsonConverterTests
{
	private class TestObject
	{
		public IntVector4 Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new IntVector4JsonConverter() },
		};

		var json = """{"Position":null}""";
		IntVector4 expectedResult = default;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Position = new IntVector4(1, -2, 3, 4) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new IntVector4JsonConverter() },
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.X.Should().Be(1);
		result.Position.Y.Should().Be(-2);
		result.Position.Z.Should().Be(3);
		result.Position.W.Should().Be(4);
	}
}
