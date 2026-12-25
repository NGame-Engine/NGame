namespace NGame.Editor.Core.Icons;



public interface IEditorIconLibrary
{
	void Register(EditorIconKind kind, string key, byte[] pngBytes);
	byte[]? Find(EditorIconKind kind, string key);
}



public sealed class EditorIconLibrary : IEditorIconLibrary
{
	private readonly object _gate = new();
	private readonly Dictionary<(EditorIconKind Kind, string Key), byte[]> _icons = [];

	public void Register(EditorIconKind kind, string key, byte[] pngBytes)
	{
		var normalizedKey = NormalizeKey(kind, key);
		lock (_gate)
		{
			_icons[(kind, normalizedKey)] = pngBytes;
		}
	}


	public byte[]? Find(EditorIconKind kind, string key)
	{
		var normalizedKey = NormalizeKey(kind, key);
		lock (_gate)
		{
			return _icons.GetValueOrDefault((kind, normalizedKey));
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
