using System.Drawing;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class ColorJsonConverterTests
{
	private class TestObject
	{
		public Color Position { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new ColorJsonConverter() }
		};

		var json = """{"Position":null}""";
		Color expectedResult = default;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Position = Color.FromArgb(20, 30, 40, 50) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new ColorJsonConverter() }
		};


		// Act
		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);


		// Assert
		result!.Position.A.Should().Be(20);
		result.Position.R.Should().Be(30);
		result!.Position.G.Should().Be(40);
		result.Position.B.Should().Be(50);
	}
}
