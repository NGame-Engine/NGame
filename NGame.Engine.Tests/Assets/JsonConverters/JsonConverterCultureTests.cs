using System.Drawing;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using AwesomeAssertions;
using NGame.Assets.JsonConverters;

namespace NGame.Engine.Tests.Assets.JsonConverters;



/// <summary>
/// Every converter formats its members into a delimited string. Interpolating without
/// an explicit culture uses CurrentCulture, so on a comma-decimal locale a float's
/// decimal separator collides with the field separator — while Read parses with
/// InvariantCulture. Only the float converters were affected: integer members use the
/// default "G" format, which never groups. TimeSpanJsonConverter is exempt too, it
/// writes raw ticks as a JSON number.
/// </summary>
public class JsonConverterCultureTests
{
	[Fact]
	public void Write_UnderCommaDecimalCulture_StaysInvariant()
	{
		using var _ = CurrentCultureScope.Use("de-DE");

		// Decimal comma colliding with the ',' field separator.
		AssertInvariant(new Vector2JsonConverter(), new Vector2(1.25f, 2.5f), """ "1.25,2.5" """);
		AssertInvariant(
			new Vector3JsonConverter(),
			new Vector3(1.25f, 2.5f, -0.5f),
			""" "1.25,2.5,-0.5" """
		);
		AssertInvariant(
			new QuaternionJsonConverter(),
			new Quaternion(0.25f, 0.5f, 0.75f, 1f),
			""" "0.25,0.5,0.75,1" """
		);

		// Decimal comma colliding with the ';' field separator.
		AssertInvariant(new PointFJsonConverter(), new PointF(1.25f, 2.5f), """ "1.25;2.5" """);
		AssertInvariant(new SizeFJsonConverter(), new SizeF(0.5f, 1024.5f), """ "0.5;1024.5" """);
		AssertInvariant(
			new RectangleFJsonConverter(),
			new RectangleF(1.5f, 2.5f, 3.5f, 4.5f),
			""" "1.5;2.5;3.5;4.5" """
		);

		// Integer members were never vulnerable: the default "G" format does not apply
		// group separators in any culture. Pinned anyway, so that adding a format
		// specifier cannot silently reintroduce the defect.
		AssertInvariant(new PointJsonConverter(), new Point(1024, 2048), """ "1024;2048" """);
		AssertInvariant(new SizeJsonConverter(), new Size(4096, 1536), """ "4096;1536" """);
		AssertInvariant(
			new RectangleJsonConverter(),
			new Rectangle(1024, 0, 2048, 1536),
			""" "1024;0;2048;1536" """
		);

		// Already correct before the fix (components are 0-255), pinned for uniformity.
		AssertInvariant(
			new ColorJsonConverter(),
			Color.FromArgb(255, 220, 20, 60),
			""" "255,220,20,60" """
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
