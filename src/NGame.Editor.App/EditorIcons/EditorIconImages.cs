using Avalonia.Media.Imaging;
using Microsoft.Extensions.Logging;
using NGame.Editor.Core.Icons;

namespace NGame.Editor.App.EditorIcons;



public interface IEditorIconImages
{
	Bitmap Directory { get; }
	Bitmap Unknown { get; }

	Bitmap? Find(EditorIconKind kind, string key);
}



public sealed class EditorIconImages(
	IEditorIconLibrary iconLibrary,
	ILogger<EditorIconImages> logger
) : IEditorIconImages
{
	private const int MaxIconBytes = 4 * 1024 * 1024;

	private readonly object _gate = new();

	private readonly Dictionary<(EditorIconKind Kind, string Key), (byte[] Bytes, Bitmap Bitmap)>
		_decoded = [];

	private readonly Lazy<Bitmap> _directory = new(() => LoadFallback("directory.png"));
	private readonly Lazy<Bitmap> _unknown = new(() => LoadFallback("unknown.png"));

	public Bitmap Directory => _directory.Value;
	public Bitmap Unknown => _unknown.Value;


	public Bitmap? Find(EditorIconKind kind, string key)
	{
		var bytes = iconLibrary.Find(kind, key);
		if (bytes == null) return null;

		var cacheKey = (kind, EditorIconLibrary.NormalizeKey(kind, key));

		lock (_gate)
		{
			if (_decoded.TryGetValue(cacheKey, out var existing))
			{
				if (ReferenceEquals(existing.Bytes, bytes)) return existing.Bitmap;
				_decoded.Remove(cacheKey);
			}

			var bitmap = Decode(bytes, $"{kind} icon '{key}'");
			if (bitmap != null) _decoded[cacheKey] = (bytes, bitmap);
			return bitmap;
		}
	}


	private Bitmap? Decode(byte[] bytes, string description)
	{
		if (bytes.Length == 0 || bytes.Length > MaxIconBytes)
		{
			logger.LogWarning("{Description} has an invalid size", description);
			return null;
		}

		try
		{
			using var stream = new MemoryStream(bytes);
			return new Bitmap(stream);
		}
		catch (Exception e)
		{
			logger.LogWarning(e, "{Description} is not a readable image", description);
			return null;
		}
	}


	private static Bitmap LoadFallback(string fileName)
	{
		const string prefix = "NGame.Editor.App.EditorApplicationAssets.";
		var resourceName = $"{prefix}{fileName}";

		using var stream = typeof(EditorIconImages).Assembly.GetManifestResourceStream(
			resourceName
		) ?? throw new InvalidOperationException(
			$"Missing embedded resource '{resourceName}'"
		);

		return new Bitmap(stream);
	}
}
