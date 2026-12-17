using System.Drawing;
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
			new QuaternionJsonConverter(),
			new ColorJsonConverter(),
			new PointJsonConverter(),
			new PointFJsonConverter(),
			new SizeJsonConverter(),
			new SizeFJsonConverter(),
			new RectangleJsonConverter(),
			new RectangleFJsonConverter(),
			new IntVector2JsonConverter(),
			new IntVector3JsonConverter(),
			new IntVector4JsonConverter()
		}
	};


	[Theory]
	[InlineData(typeof(Vector2TestObject), "{\"Value\":\"1\"}", "Vector2")]
	[InlineData(typeof(Vector2TestObject), "{\"Value\":\"1,2,3\"}", "Vector2")]
	[InlineData(typeof(Vector3TestObject), "{\"Value\":\"1,2\"}", "Vector3")]
	[InlineData(typeof(Vector3TestObject), "{\"Value\":\"1,2,3,4\"}", "Vector3")]
	[InlineData(typeof(QuaternionTestObject), "{\"Value\":\"1,2,3\"}", "Quaternion")]
	[InlineData(typeof(QuaternionTestObject), "{\"Value\":\"1,2,3,4,5\"}", "Quaternion")]
	[InlineData(typeof(ColorTestObject), "{\"Value\":\"1,2,3\"}", "Color")]
	[InlineData(typeof(ColorTestObject), "{\"Value\":\"1,2,3,4,5\"}", "Color")]
	[InlineData(typeof(PointTestObject), "{\"Value\":\"1\"}", "Point")]
	[InlineData(typeof(PointTestObject), "{\"Value\":\"1;2;3\"}", "Point")]
	[InlineData(typeof(PointFTestObject), "{\"Value\":\"1\"}", "PointF")]
	[InlineData(typeof(PointFTestObject), "{\"Value\":\"1;2;3\"}", "PointF")]
	[InlineData(typeof(SizeTestObject), "{\"Value\":\"1\"}", "Size")]
	[InlineData(typeof(SizeTestObject), "{\"Value\":\"1;2;3\"}", "Size")]
	[InlineData(typeof(SizeFTestObject), "{\"Value\":\"1\"}", "SizeF")]
	[InlineData(typeof(SizeFTestObject), "{\"Value\":\"1;2;3\"}", "SizeF")]
	[InlineData(typeof(RectangleTestObject), "{\"Value\":\"1;2;3\"}", "Rectangle")]
	[InlineData(typeof(RectangleTestObject), "{\"Value\":\"1;2;3;4;5\"}", "Rectangle")]
	[InlineData(typeof(RectangleFTestObject), "{\"Value\":\"1;2;3\"}", "RectangleF")]
	[InlineData(typeof(RectangleFTestObject), "{\"Value\":\"1;2;3;4;5\"}", "RectangleF")]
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


	private class QuaternionTestObject
	{
		public Quaternion Value { get; init; }
	}


	private class ColorTestObject
	{
		public Color Value { get; init; }
	}


	private class PointTestObject
	{
		public Point Value { get; init; }
	}


	private class PointFTestObject
	{
		public PointF Value { get; init; }
	}


	private class SizeTestObject
	{
		public Size Value { get; init; }
	}


	private class SizeFTestObject
	{
		public SizeF Value { get; init; }
	}


	private class RectangleTestObject
	{
		public Rectangle Value { get; init; }
	}


	private class RectangleFTestObject
	{
		public RectangleF Value { get; init; }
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
