using Avalonia.Media.Imaging;
using Microsoft.Extensions.Logging;
using NGame.Editor;

namespace NGame.Editor.App.EditorIcons;



public interface IEditorPreviewImages
{
	Task<Bitmap?> GetAsync(
		string filePath,
		string? assetDiscriminator,
		int size,
		EditorPreviewProvider provider,
		CancellationToken cancellationToken
	);
}



public sealed class EditorPreviewImages(ILogger<EditorPreviewImages> logger)
	: IEditorPreviewImages
{
	private const int MaxPreviewBytes = 16 * 1024 * 1024;
	private const int MaxPreviewDimension = 2048;

	private readonly object _gate = new();
	private readonly Dictionary<PreviewKey, Bitmap> _cache = [];


	public async Task<Bitmap?> GetAsync(
		string filePath,
		string? assetDiscriminator,
		int size,
		EditorPreviewProvider provider,
		CancellationToken cancellationToken
	)
	{
		var key = CreateKey(filePath, assetDiscriminator, size);

		lock (_gate)
		{
			if (_cache.TryGetValue(key, out var cached)) return cached;
		}

		byte[]? bytes;
		try
		{
			var context = new EditorPreviewContext(
				filePath,
				assetDiscriminator,
				size,
				cancellationToken
			);

			bytes = await Task.Run(
				async () => await provider(context),
				cancellationToken
			);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			return null;
		}
		catch (Exception e)
		{
			logger.LogWarning(e, "Preview provider failed for {File}", filePath);
			return null;
		}

		if (bytes == null || bytes.Length == 0) return null;

		if (bytes.Length > MaxPreviewBytes)
		{
			logger.LogWarning("Preview for {File} is too large", filePath);
			return null;
		}

		var bitmap = Decode(bytes, filePath);
		if (bitmap == null) return null;

		lock (_gate)
		{
			if (_cache.TryGetValue(key, out var existing))
			{
				bitmap.Dispose();
				return existing;
			}

			var staleKeys = _cache.Keys
				.Where(x => x.FilePath == key.FilePath && x != key)
				.ToArray();

			foreach (var staleKey in staleKeys)
			{
				_cache.Remove(staleKey);
			}

			_cache[key] = bitmap;
			return bitmap;
		}
	}


	private Bitmap? Decode(byte[] bytes, string filePath)
	{
		Bitmap bitmap;

		try
		{
			using var stream = new MemoryStream(bytes);
			bitmap = new Bitmap(stream);
		}
		catch (Exception e)
		{
			logger.LogWarning(e, "Preview for {File} is not a readable image", filePath);
			return null;
		}

		if (bitmap.PixelSize.Width <= MaxPreviewDimension &&
			bitmap.PixelSize.Height <= MaxPreviewDimension)
		{
			return bitmap;
		}

		logger.LogWarning("Preview for {File} is too large", filePath);
		bitmap.Dispose();
		return null;
	}


	private static PreviewKey CreateKey(
		string filePath,
		string? assetDiscriminator,
		int size
	)
	{
		long lastWriteTicks = 0;
		long length = 0;

		try
		{
			var info = new FileInfo(filePath);
			if (info.Exists)
			{
				lastWriteTicks = info.LastWriteTimeUtc.Ticks;
				length = info.Length;
			}
		}
		catch (Exception e) when (e is IOException or UnauthorizedAccessException)
		{
		}

		return new PreviewKey(
			filePath,
			lastWriteTicks,
			length,
			size,
			assetDiscriminator
		);
	}


	private readonly record struct PreviewKey(
		string FilePath,
		long LastWriteTicksUtc,
		long Length,
		int Size,
		string? AssetDiscriminator
	);
}
