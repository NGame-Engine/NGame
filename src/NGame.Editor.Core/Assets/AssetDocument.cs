using System.Text.Json;
using System.Text.Json.Nodes;
using ErrorOr;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Assets;



public sealed class AssetDocument
{
	private static readonly JsonSerializerOptions WriteOptions = new()
	{
		WriteIndented = true,
	};

	private long _revisionCounter;
	private long _currentRevision;
	private long _savedRevision;


	public AssetFile Source { get; }
	public JsonObject Root { get; }
	public bool AutoSave { get; set; }
	public long CurrentRevision => Interlocked.Read(ref _currentRevision);
	public long SavedRevision => Interlocked.Read(ref _savedRevision);
	public bool IsDirty => CurrentRevision != SavedRevision;

	public event Action? Saved;

	public event Action? Changed;

	public event Action<DocumentChange>? ScopedChanged;


	private AssetDocument(AssetFile file, JsonObject root)
	{
		Source = file;
		Root = root;
	}


	public static ErrorOr<AssetDocument> Open(AssetFile file) =>
		TryHelper.Try(() =>
		{
			var node = JsonNode.Parse(File.ReadAllText(file.FilePath));

			return node is JsonObject root
				? new AssetDocument(file, root)
				: throw new InvalidOperationException(
					$"Asset file '{file.FilePath}' is not a JSON object."
				);
		});


	public long MarkChanged() => MarkChanged(DocumentChange.AssetRoot);


	internal long MarkChanged(DocumentChange change)
	{
		var revision = Interlocked.Increment(ref _revisionCounter);
		Interlocked.Exchange(ref _currentRevision, revision);
		NotifyChanged(change);
		return revision;
	}


	internal void RestoreRevision(long revision, DocumentChange change)
	{
		Interlocked.Exchange(ref _currentRevision, revision);
		NotifyChanged(change);
	}


	internal void MarkSaved(long revision)
	{
		Interlocked.Exchange(ref _savedRevision, revision);
		Saved?.Invoke();
	}


	public string Serialize() => Root.ToJsonString(WriteOptions);


	public ErrorOr<Success> Save()
	{
		var revision = CurrentRevision;
		var json = Serialize();
		var result = WriteAtomically(Source.FilePath, json);

		if (!result.IsError) MarkSaved(revision);

		return result;
	}


	internal static ErrorOr<Success> WriteAtomically(string filePath, string json) =>
		TryHelper.Try(() =>
		{
			var temporaryPath = $"{filePath}_TEMP";

			File.WriteAllText(temporaryPath, json);
			File.Move(temporaryPath, filePath, true);

			return Result.Success;
		});


	private void NotifyChanged(DocumentChange change)
	{
		Changed?.Invoke();
		ScopedChanged?.Invoke(change);
	}
}
