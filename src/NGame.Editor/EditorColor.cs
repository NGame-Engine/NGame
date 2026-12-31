using System.Globalization;

namespace NGame.Editor;



/// <summary>
/// An RGBA color passed between the editor and its plugins.
/// </summary>
public readonly record struct EditorColor(byte R, byte G, byte B, byte A)
{
	/// <summary>
	/// Tries to parse a color from <c>#RRGGBB</c> or <c>#RRGGBBAA</c>.
	/// The leading <c>#</c> is optional.
	/// </summary>
	public static bool TryParse(string? text, out EditorColor color)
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

			color = new EditorColor(r, g, b, 255);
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

			color = new EditorColor(r, g, b, a);
			return true;
		}

		return false;
	}


	/// <summary>
	/// Formats the color as <c>#RRGGBBAA</c>.
	/// </summary>
	public string ToHexString() =>
		FormattableString.Invariant($"#{R:X2}{G:X2}{B:X2}{A:X2}");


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
