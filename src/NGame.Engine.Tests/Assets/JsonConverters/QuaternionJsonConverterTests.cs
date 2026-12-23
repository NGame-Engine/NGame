using System.Numerics;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class QuaternionJsonConverterTests
{
	private class TestObject
	{
		public Quaternion Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new QuaternionJsonConverter() },
		};

		var json = """{"Position":null}""";

		Quaternion expectedResult = default;


		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject
		{ Position = new Quaternion(1.0f, 2.0f, 3.0f, 4.0f) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new QuaternionJsonConverter() },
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
