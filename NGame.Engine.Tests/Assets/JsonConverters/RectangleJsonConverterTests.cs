using System.Drawing;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class RectangleJsonConverterTests
{
	private class TestObject
	{
		public Rectangle Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new RectangleJsonConverter() }
		};

		var json = """{"Position":null}""";
		Rectangle expectedResult = default;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Position = new Rectangle(1, 2, 3, 4) };

		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new RectangleJsonConverter() }
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.X.Should().Be(1);
		result.Position.Y.Should().Be(2);
		result.Position.Width.Should().Be(3);
		result.Position.Height.Should().Be(4);
	}
}
