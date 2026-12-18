using System.Text.Json;
using NGame.Assets;

namespace NGame.Editor.Core.Assets;



public interface IAssetFileIndex
{
	IReadOnlyList<AssetFile> Files { get; }

	/// <summary>
	/// Raised after the index picked up a change on disk. Comes from a worker
	/// thread when a file watcher triggered it.
	/// </summary>
	event Action? Changed;

	AssetFile? TryGetById(Guid id);
	IReadOnlyList<AssetFile> GetByDiscriminator(string discriminator);
	void Refresh();
}



internal sealed class AssetFileIndex : IAssetFileIndex, IDisposable
{
	private readonly string _projectDirectory;
	private readonly FileSystemWatcher _watcher;
	private readonly Timer _debounce;

	private IReadOnlyList<AssetFile> _files = [];


	public IReadOnlyList<AssetFile> Files => _files;

	public event Action? Changed;


	public AssetFileIndex(string projectDirectory)
	{
		_projectDirectory = projectDirectory;
		_debounce = new Timer(_ => Refresh(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
		_watcher = new FileSystemWatcher(projectDirectory)
		{
			IncludeSubdirectories = true,
			Filter = $"*{AssetFileConventions.SidecarSuffix}",
			NotifyFilter =
				NotifyFilters.FileName |
				NotifyFilters.LastWrite |
				NotifyFilters.Size
		};
	}


	public void Start()
	{
		Refresh();

		_watcher.Changed += OnFileChanged;
		_watcher.Created += OnFileChanged;
		_watcher.Deleted += OnFileChanged;
		_watcher.Renamed += OnFileChanged;
		_watcher.EnableRaisingEvents = true;
	}


	public AssetFile? TryGetById(Guid id) =>
		Files.FirstOrDefault(x => x.Id == id);


	public IReadOnlyList<AssetFile> GetByDiscriminator(string discriminator) =>
		Files.Where(x => x.Discriminator == discriminator).ToList();


	public void Refresh()
	{
		var files = new List<AssetFile>();

		foreach (var filePath in EnumerateSidecars(_projectDirectory))
		{
			var file = Read(filePath);
			if (file != null) files.Add(file);
		}

		_files = files;
		Changed?.Invoke();
	}


	public void Dispose()
	{
		_watcher.Dispose();
		_debounce.Dispose();
	}


	private void OnFileChanged(object sender, FileSystemEventArgs e) =>
		_debounce.Change(TimeSpan.FromMilliseconds(200), Timeout.InfiniteTimeSpan);


	private static IEnumerable<string> EnumerateSidecars(string directory)
	{
		var pending = new Stack<string>();
		pending.Push(directory);

		while (pending.Count > 0)
		{
			var current = pending.Pop();

			foreach (var file in Directory.EnumerateFiles(
				current,
				$"*{AssetFileConventions.SidecarSuffix}"
			))
			{
				yield return file;
			}

			foreach (var child in Directory.EnumerateDirectories(current))
			{
				var name = Path.GetFileName(child);
				if (AssetFileConventions.IgnoredFolders.Contains(name)) continue;

				pending.Push(child);
			}
		}
	}


	private static AssetFile? Read(string filePath)
	{
		try
		{
			using var document = JsonDocument.Parse(File.ReadAllText(filePath));
			var root = document.RootElement;

			if (!root.TryGetProperty(
					AssetConventions.DiscriminatorPropertyName,
					out var discriminatorElement)) return null;
			if (!root.TryGetProperty(AssetConventions.IdPropertyName, out var idElement)) return null;

			var discriminator = discriminatorElement.GetString();
			if (discriminator == null || !idElement.TryGetGuid(out var id)) return null;

			var dataFilePath = filePath[..^AssetFileConventions.SidecarSuffix.Length];

			return new AssetFile(
				filePath,
				id,
				discriminator,
				File.Exists(dataFilePath) ? dataFilePath : null
			);
		}
		catch (Exception e) when (e is IOException or JsonException)
		{
			return null;
		}
	}
}
