using System.Drawing;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class RectangleFJsonConverterTests
{
	private class TestObject
	{
		public RectangleF Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new RectangleFJsonConverter() }
		};

		var json = """{"Position":null}""";
		RectangleF expectedResult = default;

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
			{ Position = new RectangleF(1.0f, 2.0f, 3.0f, 4.0f) };

		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new RectangleFJsonConverter() }
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.X.Should().Be(1.0f);
		result.Position.Y.Should().Be(2.0f);
		result.Position.Width.Should().Be(3.0f);
		result.Position.Height.Should().Be(4.0f);
	}
}
