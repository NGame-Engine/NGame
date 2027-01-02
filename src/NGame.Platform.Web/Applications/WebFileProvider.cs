using System.Collections;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace NGame.Platform.Web.Applications;



internal sealed class WebFileProvider : IFileProvider
{
	private const string ManifestFileName = "ngame-web-files.txt";

	private readonly Dictionary<string, string> _filePaths =
		new(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, string> _directoryPaths =
		new(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, List<WebFileInfo>> _directoryChildren =
		new(StringComparer.OrdinalIgnoreCase);


	public WebFileProvider()
	{
		var manifest = WebFileInterop.ReadText(ManifestFileName);
		if (string.IsNullOrWhiteSpace(manifest)) return;

		foreach (var line in manifest.Split('\n'))
		{
			var path = Normalize(line);
			if (path.Length == 0) continue;

			_filePaths[path] = path;
			AddDirectories(path);
		}

		BuildChildren();
	}


	public IFileInfo GetFileInfo(string subpath)
	{
		var path = Normalize(subpath);
		if (path.Length == 0)
		{
			return new WebFileInfo(string.Empty, true, true);
		}

		if (_directoryPaths.TryGetValue(path, out var directoryPath))
		{
			return new WebFileInfo(directoryPath, true, true);
		}

		if (_filePaths.TryGetValue(path, out var filePath))
		{
			return new WebFileInfo(filePath, true, false);
		}

		return new WebFileInfo(path, false, false);
	}


	public IDirectoryContents GetDirectoryContents(string subpath)
	{
		var path = Normalize(subpath);
		if (!_directoryPaths.ContainsKey(path))
		{
			return new WebDirectoryContents([], false);
		}

		return new WebDirectoryContents(
			_directoryChildren.TryGetValue(path, out var children)
				? children
				: [],
			true
		);
	}


	public IChangeToken Watch(string filter) => NullChangeToken.Singleton;


	private void AddDirectories(string filePath)
	{
		var current = filePath;
		while (true)
		{
			var separatorIndex = current.LastIndexOf('/');
			if (separatorIndex < 0) break;

			current = current[..separatorIndex];
			if (current.Length == 0) break;
			_directoryPaths[current] = current;
		}
	}


	private void BuildChildren()
	{
		var children = new Dictionary<string, List<WebFileInfo>>(
			StringComparer.OrdinalIgnoreCase
		);

		foreach (var directoryPath in _directoryPaths.Values)
		{
			var parent = GetParent(directoryPath);
			if (parent is null) continue;

			AddChild(
				children,
				parent,
				new WebFileInfo(directoryPath, true, true)
			);
		}

		foreach (var filePath in _filePaths.Values)
		{
			var parent = GetParent(filePath);
			if (parent is null) continue;

			AddChild(
				children,
				parent,
				new WebFileInfo(filePath, true, false)
			);
		}

		foreach (var (parent, entries) in children)
		{
			_directoryChildren[parent] = entries;
		}
	}


	private static void AddChild(
		Dictionary<string, List<WebFileInfo>> children,
		string parent,
		WebFileInfo child
	)
	{
		if (!children.TryGetValue(parent, out var entries))
		{
			entries = [];
			children[parent] = entries;
		}

		entries.Add(child);
	}


	private static string? GetParent(string path)
	{
		var separatorIndex = path.LastIndexOf('/');
		return separatorIndex < 0 ? null : path[..separatorIndex];
	}


	private static string Normalize(string path) =>
		path.Replace('\\', '/').Trim().Trim('/');
}



internal sealed class WebDirectoryContents(
	IReadOnlyList<IFileInfo> entries,
	bool exists
) : IDirectoryContents
{
	public bool Exists { get; } = exists;


	public IEnumerator<IFileInfo> GetEnumerator() =>
		entries.GetEnumerator();


	IEnumerator IEnumerable.GetEnumerator() =>
		GetEnumerator();
}



internal sealed class WebFileInfo(
	string subPath,
	bool exists,
	bool isDirectory
) : IFileInfo
{
	private byte[]? _bytes;

	public bool Exists { get; } = exists;
	public long Length => IsDirectory ? 0 : GetBytes().Length;
	public string? PhysicalPath => null;
	public string Name => Path.GetFileName(subPath);
	public DateTimeOffset LastModified => DateTimeOffset.UnixEpoch;
	public bool IsDirectory { get; } = isDirectory;


	public Stream CreateReadStream()
	{
		if (!Exists)
		{
			throw new FileNotFoundException($"Web file '{subPath}' does not exist.");
		}

		if (IsDirectory)
		{
			throw new InvalidOperationException(
				$"Web path '{subPath}' is a directory."
			);
		}

		return new MemoryStream(GetBytes(), false);
	}


	private byte[] GetBytes()
	{
		if (_bytes != null) return _bytes;

		_bytes = WebFileInterop.ReadBytes(subPath)
			?? throw new FileNotFoundException(
				$"Unable to download web file '{subPath}'."
			);
		return _bytes;
	}
}
