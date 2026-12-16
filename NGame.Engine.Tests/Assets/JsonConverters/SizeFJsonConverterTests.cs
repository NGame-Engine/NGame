using System.Drawing;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class SizeFJsonConverterTests
{
	private class TestObject
	{
		public SizeF Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new SizeFJsonConverter() }
		};

		var json = """{"Position":null}""";
		SizeF expectedResult = default;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Position = new SizeF(1.0f, 2.0f) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new SizeFJsonConverter() }
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Width.Should().Be(1.0f);
		result.Position.Height.Should().Be(2.0f);
	}
}
