namespace NGame.Editor.Core.Icons;



public interface IEditorIconLibrary
{
	void Register(EditorIconKind kind, string key, byte[] pngBytes);
	void Register(EditorIconKind kind, string key, byte[] pngBytes, string source);
	byte[]? Find(EditorIconKind kind, string key);

	IReadOnlyList<string> GetIconSources();
	void SetPreferredSourceOrder(IReadOnlyList<string> order);
}



public sealed class EditorIconLibrary : IEditorIconLibrary
{
	private readonly object _gate = new();

	private readonly Dictionary<(EditorIconKind Kind, string Key),
		Dictionary<string, byte[]>> _icons = [];

	private readonly List<string> _sourceOrder = [];
	private List<string> _preferredSourceOrder = [];


	public void Register(EditorIconKind kind, string key, byte[] pngBytes) =>
		Register(kind, key, pngBytes, "");


	public void Register(
		EditorIconKind kind,
		string key,
		byte[] pngBytes,
		string source
	)
	{
		var normalizedKey = NormalizeKey(kind, key);

		lock (_gate)
		{
			if (!_icons.TryGetValue((kind, normalizedKey), out var sources))
			{
				sources = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
				_icons[(kind, normalizedKey)] = sources;
			}

			sources[source] = pngBytes;

			_sourceOrder.RemoveAll(x =>
				string.Equals(x, source, StringComparison.OrdinalIgnoreCase)
			);
			_sourceOrder.Add(source);
		}
	}


	public byte[]? Find(EditorIconKind kind, string key)
	{
		var normalizedKey = NormalizeKey(kind, key);

		lock (_gate)
		{
			if (!_icons.TryGetValue((kind, normalizedKey), out var sources)) return null;

			byte[]? result = null;

			foreach (var source in GetEffectiveOrder())
			{
				if (sources.TryGetValue(source, out var bytes)) result = bytes;
			}

			return result;
		}
	}


	public IReadOnlyList<string> GetIconSources()
	{
		lock (_gate)
		{
			var sourcesWithIcons = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			foreach (var sources in _icons.Values)
			{
				foreach (var source in sources.Keys)
				{
					if (source.Length > 0) sourcesWithIcons.Add(source);
				}
			}

			return GetEffectiveOrder()
				.Where(sourcesWithIcons.Contains)
				.ToList();
		}
	}


	public void SetPreferredSourceOrder(IReadOnlyList<string> order)
	{
		lock (_gate)
		{
			_preferredSourceOrder = [.. order];
		}
	}


	private IEnumerable<string> GetEffectiveOrder()
	{
		var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		foreach (var source in _preferredSourceOrder)
		{
			if (seen.Add(source)) yield return source;
		}

		foreach (var source in _sourceOrder)
		{
			if (seen.Add(source)) yield return source;
		}
	}


	public static string NormalizeKey(EditorIconKind kind, string key) =>
		kind == EditorIconKind.File ? NormalizeExtension(key) : key;


	public static string NormalizeExtension(string extension)
	{
		var trimmed = extension.Trim();
		if (trimmed.Length == 0) return "";

		return trimmed.StartsWith('.')
			? trimmed.ToLowerInvariant()
			: $".{trimmed.ToLowerInvariant()}";
	}
}
