using System.Globalization;
using System.Runtime.InteropServices;

namespace NGame.Engine;



/// <summary>
/// An RGBA color with one byte per channel.
/// The channels are stored in R, G, B, A order, so graphics APIs can read the
/// value directly as a normalized color attribute.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct Color32 : IEquatable<Color32>
{
	/// <summary>The red channel.</summary>
	public readonly byte R;

	/// <summary>The green channel.</summary>
	public readonly byte G;

	/// <summary>The blue channel.</summary>
	public readonly byte B;

	/// <summary>The alpha channel.</summary>
	public readonly byte A;


	/// <summary>Opaque black.</summary>
	public static readonly Color32 Black = new(0, 0, 0, 255);

	/// <summary>Opaque white.</summary>
	public static readonly Color32 White = new(255, 255, 255, 255);

	/// <summary>Fully transparent black.</summary>
	public static readonly Color32 Transparent = new(0, 0, 0, 0);


	/// <summary>
	/// Creates a color with all four channels set to <paramref name="value"/>.
	/// </summary>
	public Color32(byte value)
		: this(value, value, value, value)
	{
	}

	/// <summary>
	/// Creates a color from its channels.
	/// </summary>
	public Color32(byte r, byte g, byte b, byte a)
	{
		R = r;
		G = g;
		B = b;
		A = a;
	}


	/// <summary>
	/// Deconstructs the color into its channels.
	/// </summary>
	public void Deconstruct(out byte r, out byte g, out byte b, out byte a)
	{
		r = R;
		g = G;
		b = B;
		a = A;
	}


	/// <summary>
	/// Parses a color from <c>#RRGGBB</c> or <c>#RRGGBBAA</c>.
	/// The leading <c>#</c> is optional.
	/// </summary>
	public static Color32 Parse(string text)
	{
		if (TryParse(text, out var color)) return color;

		throw new FormatException(
			$"Expected '#RRGGBB' or '#RRGGBBAA' for Color32, got '{text}'."
		);
	}


	/// <summary>
	/// Tries to parse a color from <c>#RRGGBB</c> or <c>#RRGGBBAA</c>.
	/// The leading <c>#</c> is optional.
	/// </summary>
	public static bool TryParse(string? text, out Color32 color)
	{
		color = default;

		if (string.IsNullOrWhiteSpace(text)) return false;

		var hex = text.AsSpan().Trim();
		if (!hex.IsEmpty && hex[0] == '#') hex = hex[1..];

		if (hex.Length == 6)
		{
			if (!TryParseChannel(hex[0..2], out var r) ||
				!TryParseChannel(hex[2..4], out var g) ||
				!TryParseChannel(hex[4..6], out var b))
			{
				return false;
			}

			color = new Color32(r, g, b, 255);
			return true;
		}

		if (hex.Length == 8)
		{
			if (!TryParseChannel(hex[0..2], out var r) ||
				!TryParseChannel(hex[2..4], out var g) ||
				!TryParseChannel(hex[4..6], out var b) ||
				!TryParseChannel(hex[6..8], out var a))
			{
				return false;
			}

			color = new Color32(r, g, b, a);
			return true;
		}

		return false;
	}


	/// <summary>
	/// Formats the color as <c>#RRGGBBAA</c>.
	/// </summary>
	public string ToHexString() =>
		FormattableString.Invariant($"#{R:X2}{G:X2}{B:X2}{A:X2}");


	public static bool operator ==(Color32 left, Color32 right) =>
		left.Equals(right);

	public static bool operator !=(Color32 left, Color32 right) =>
		!left.Equals(right);


	public bool Equals(Color32 other) =>
		(R == other.R) && (G == other.G) && (B == other.B) && (A == other.A);

	public override bool Equals(object? obj) => obj is Color32 other && Equals(other);

	public override int GetHashCode() => HashCode.Combine(R, G, B, A);

	public override string ToString() => ToHexString();


	private static bool TryParseChannel(
		ReadOnlySpan<char> text,
		out byte value
	) =>
		byte.TryParse(
			text,
			NumberStyles.HexNumber,
			CultureInfo.InvariantCulture,
			out value
		);
}
