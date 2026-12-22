using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



public class JsonConverterCultureTests
{
	[Fact]
	public void Write_UnderCommaDecimalCulture_StaysInvariant()
	{
		using var _ = CurrentCultureScope.Use("de-DE");

		AssertInvariant(new Vector2JsonConverter(), new Vector2(1.25f, 2.5f),
			""" "1.25;2.5" """);
		AssertInvariant(
			new Vector3JsonConverter(),
			new Vector3(1.25f, 2.5f, -0.5f),
			""" "1.25;2.5;-0.5" """
		);
		AssertInvariant(
			new Vector4JsonConverter(),
			new Vector4(1.25f, 2.5f, -0.5f, 0.75f),
			""" "1.25;2.5;-0.5;0.75" """
		);
		AssertInvariant(
			new QuaternionJsonConverter(),
			new Quaternion(0.25f, 0.5f, 0.75f, 1f),
			""" "0.25;0.5;0.75;1" """
		);

		AssertInvariant(new IntVector2JsonConverter(), new IntVector2(-25, 100),
			""" "-25;100" """);
		AssertInvariant(
			new IntVector3JsonConverter(),
			new IntVector3(-25, 100, 0),
			""" "-25;100;0" """
		);
		AssertInvariant(
			new IntVector4JsonConverter(),
			new IntVector4(-25, 100, 0, 7),
			""" "-25;100;0;7" """
		);
	}


	private static void AssertInvariant<T>(
		JsonConverter<T> converter,
		T value,
		string expectedJson
	)
	{
		var options = new JsonSerializerOptions { Converters = { converter } };

		var json = JsonSerializer.Serialize(value, options);
		json.Should().Be(expectedJson.Trim());

		JsonSerializer.Deserialize<T>(json, options)!.Should().Be(value);
	}



	private sealed class CurrentCultureScope : IDisposable
	{
		private readonly CultureInfo _previous = CultureInfo.CurrentCulture;


		public static CurrentCultureScope Use(string name)
		{
			var scope = new CurrentCultureScope();
			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
			return scope;
		}


		public void Dispose() => CultureInfo.CurrentCulture = _previous;
	}
}
