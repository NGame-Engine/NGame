using System.Numerics;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class Vector4JsonConverterTests
{
	private class TestObject
	{
		public Vector4 Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new Vector4JsonConverter() },
		};

		var json = """{"Position":null}""";
		Vector4 expectedResult = default;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Position = new Vector4(1.0f, 2.0f, 3.0f, 4.0f) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new Vector4JsonConverter() },
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.X.Should().Be(1.0f);
		result.Position.Y.Should().Be(2.0f);
		result.Position.Z.Should().Be(3.0f);
		result.Position.W.Should().Be(4.0f);
	}
}
