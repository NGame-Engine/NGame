namespace NGame.Engine;



/// <summary>
/// Helpers for the data file extensions an asset type declares, such as
/// <c>.png</c> for a texture. Extensions are normalized to lowercase and
/// include a leading dot.
/// </summary>
public static class AssetDataExtensions
{
	public static string Normalize(string extension)
	{
		if (!TryNormalize(extension, out var normalized))
		{
			throw new ArgumentException(
				$"'{extension}' is not a valid asset data file extension.",
				nameof(extension)
			);
		}

		return normalized;
	}


	public static bool TryNormalize(string? extension, out string normalized)
	{
		normalized = "";

		if (string.IsNullOrWhiteSpace(extension)) return false;

		var trimmed = extension.Trim();
		if (trimmed[0] != '.') trimmed = $".{trimmed}";
		if (trimmed.Length < 2) return false;

		for (var index = 1; index < trimmed.Length; index++)
		{
			var c = trimmed[index];

			if (c == '.')
			{
				if (index == trimmed.Length - 1 || trimmed[index - 1] == '.')
				{
					return false;
				}

				continue;
			}

			if (!char.IsLetterOrDigit(c) && c != '-' && c != '_' && c != '+')
			{
				return false;
			}
		}

		normalized = trimmed.ToLowerInvariant();
		return true;
	}
}
