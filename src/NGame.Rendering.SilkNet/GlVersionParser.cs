namespace NGame.Rendering.SilkNet;



internal static class GlVersionParser
{
	private const string OpenGlEsPrefix = "OpenGL ES";


	public static GlDialect Parse(string versionString)
	{
		if (string.IsNullOrWhiteSpace(versionString))
		{
			throw new NotSupportedException("The graphics context reported no version.");
		}

		var isEs = versionString.StartsWith(
			OpenGlEsPrefix,
			StringComparison.OrdinalIgnoreCase
		);
		var searchStart = isEs ? OpenGlEsPrefix.Length : 0;
		var (major, minor) = ParseMajorMinor(versionString, searchStart);

		if (isEs)
		{
			if (major < 3)
			{
				throw new NotSupportedException(
					$"OpenGL ES {major}.{minor} is not supported; version 3.0 or later is required."
				);
			}

			return GlDialect.OpenGlEs3;
		}

		if (major < 3 || (major == 3 && minor < 3))
		{
			throw new NotSupportedException(
				$"OpenGL {major}.{minor} is not supported; version 3.3 or later is required."
			);
		}

		return GlDialect.DesktopOpenGl3;
	}


	private static (int Major, int Minor) ParseMajorMinor(string text, int startIndex)
	{
		var index = startIndex;
		while (index < text.Length && !char.IsDigit(text[index])) index++;

		var majorStart = index;
		while (index < text.Length && char.IsDigit(text[index])) index++;
		if (majorStart == index || index >= text.Length || text[index] != '.')
		{
			throw new NotSupportedException($"Unable to parse GL version '{text}'.");
		}

		var majorSpan = text.AsSpan(majorStart, index - majorStart);
		index++;

		var minorStart = index;
		while (index < text.Length && char.IsDigit(text[index])) index++;
		if (minorStart == index)
		{
			throw new NotSupportedException($"Unable to parse GL version '{text}'.");
		}

		var minorSpan = text.AsSpan(minorStart, index - minorStart);
		if (!int.TryParse(majorSpan, out var major) ||
			!int.TryParse(minorSpan, out var minor))
		{
			throw new NotSupportedException($"Unable to parse GL version '{text}'.");
		}

		return (major, minor);
	}
}
