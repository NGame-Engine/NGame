using System.Drawing;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class SizeJsonConverterTests
{
	private class TestObject
	{
		public Size Size { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new SizeJsonConverter() }
		};

		var json = """{"Size":null}""";
		Size expectedResult = default;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Size.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Size = new Size(1, 2) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new SizeJsonConverter() }
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Size.Width.Should().Be(1);
		result.Size.Height.Should().Be(2);
	}
}
