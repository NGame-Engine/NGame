using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class TimeSpanJsonConverterTests
{
	private readonly JsonSerializerOptions _serializerOptions =
		new() { Converters = { new TimeSpanJsonConverter() } };



	private class TestObject
	{
		public TimeSpan Duration { get; init; }
	}



	[Fact]
	public void Read_null_ReturnsDefault()
	{
		// Arrange
		var json = """{"Duration":null}""";
		TimeSpan expectedResult = TimeSpan.Zero;

		// Act
		var result = JsonSerializer.Deserialize<TestObject>(json, _serializerOptions);


		// Assert
		result!.Duration.Should().Be(expectedResult);
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		// Arrange
		var testObject = new TestObject { Duration = TimeSpan.FromHours(3) };


		// Act
		var json = JsonSerializer.Serialize(testObject, _serializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, _serializerOptions);


		// Assert
		result!.Duration.TotalHours.Should().Be(3.0);
	}
}
