using System.Numerics;
using System.Text.Json;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class JsonConverterValidationTests
{
	private static readonly JsonSerializerOptions Options = new()
	{
		Converters =
		{
			new Vector2JsonConverter(),
			new Vector3JsonConverter(),
			new Vector4JsonConverter(),
			new QuaternionJsonConverter(),
			new IntVector2JsonConverter(),
			new IntVector3JsonConverter(),
			new IntVector4JsonConverter(),
		},
	};


	[Theory]
	[InlineData(typeof(Vector2TestObject), "{\"Value\":\"1\"}", "Vector2")]
	[InlineData(typeof(Vector2TestObject), "{\"Value\":\"1,2,3\"}", "Vector2")]
	[InlineData(typeof(Vector3TestObject), "{\"Value\":\"1,2\"}", "Vector3")]
	[InlineData(typeof(Vector3TestObject), "{\"Value\":\"1,2,3,4\"}", "Vector3")]
	[InlineData(typeof(Vector4TestObject), "{\"Value\":\"1;2;3\"}", "Vector4")]
	[InlineData(typeof(Vector4TestObject), "{\"Value\":\"1;2;3;4;5\"}", "Vector4")]
	[InlineData(typeof(QuaternionTestObject), "{\"Value\":\"1,2,3\"}", "Quaternion")]
	[InlineData(typeof(QuaternionTestObject), "{\"Value\":\"1,2,3,4,5\"}", "Quaternion")]
	[InlineData(typeof(IntVector2TestObject), "{\"Value\":\"1\"}", "IntVector2")]
	[InlineData(typeof(IntVector2TestObject), "{\"Value\":\"1;2;3\"}", "IntVector2")]
	[InlineData(typeof(IntVector3TestObject), "{\"Value\":\"1;2\"}", "IntVector3")]
	[InlineData(typeof(IntVector3TestObject), "{\"Value\":\"1;2;3;4\"}", "IntVector3")]
	[InlineData(typeof(IntVector4TestObject), "{\"Value\":\"1;2;3\"}", "IntVector4")]
	[InlineData(typeof(IntVector4TestObject), "{\"Value\":\"1;2;3;4;5\"}", "IntVector4")]
	public void Read_InvalidPartCount_ThrowsJsonException(Type objectType, string json, string expectedTypeName)
	{
		// Act
		var act = () => JsonSerializer.Deserialize(json, objectType, Options);


		// Assert
		act
			.Should()
			.Throw<JsonException>()
			.WithMessage($"*{expectedTypeName}*");
	}


	private class Vector2TestObject
	{
		public Vector2 Value { get; init; }
	}


	private class Vector3TestObject
	{
		public Vector3 Value { get; init; }
	}


	private class Vector4TestObject
	{
		public Vector4 Value { get; init; }
	}


	private class QuaternionTestObject
	{
		public Quaternion Value { get; init; }
	}


	private class IntVector2TestObject
	{
		public IntVector2 Value { get; init; }
	}


	private class IntVector3TestObject
	{
		public IntVector3 Value { get; init; }
	}


	private class IntVector4TestObject
	{
		public IntVector4 Value { get; init; }
	}
}
