using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;
using NGame.Engine;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class Color32JsonConverterTests
{
	private class TestObject
	{
		public Color32 Color { get; init; }
	}


	[Fact]
	public void Read_null_ReturnsDefault()
	{
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new Color32JsonConverter() },
		};

		var result = JsonSerializer.Deserialize<TestObject>(
			"""{"Color":null}""",
			jsonSerializerOptions
		);

		result!.Color.Should().Be(default(Color32));
	}


	[Fact]
	public void Serialize_Deserialize_ReturnsCorrectValues()
	{
		var testObject = new TestObject { Color = new Color32(220, 20, 60, 255) };
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new Color32JsonConverter() },
		};

		var json = JsonSerializer.Serialize(testObject, jsonSerializerOptions);
		var result = JsonSerializer.Deserialize<TestObject>(json, jsonSerializerOptions);

		json.Should().Contain("#DC143CFF");
		result!.Color.Should().Be(testObject.Color);
	}


	[Fact]
	public void Read_ShortHex_DefaultsAlphaToOpaque()
	{
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new Color32JsonConverter() },
		};

		var result = JsonSerializer.Deserialize<TestObject>(
			"""{"Color":"#112233"}""",
			jsonSerializerOptions
		);

		result!.Color.Should().Be(new Color32(0x11, 0x22, 0x33, 255));
	}


	[Theory]
	[InlineData("#12345")]
	[InlineData("#GG0000")]
	[InlineData("not-a-color")]
	public void Read_InvalidValue_ThrowsJsonException(string value)
	{
		var jsonSerializerOptions = new JsonSerializerOptions
		{
			Converters = { new Color32JsonConverter() },
		};

		var act = () => JsonSerializer.Deserialize<TestObject>(
			$$"""{"Color":"{{value}}"}""",
			jsonSerializerOptions
		);

		act.Should().Throw<JsonException>().WithMessage("*Color32*");
	}
}
