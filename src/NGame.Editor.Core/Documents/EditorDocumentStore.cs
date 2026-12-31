using System.Text.Json;
using ErrorOr;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Documents;



public interface IEditorDocumentStore : IDisposable
{
	ErrorOr<AssetDocument> OpenAsset(AssetFile file);
	ErrorOr<PrefabDocument> OpenPrefab(AssetFile file);
	void Invalidate(string filePath);
}



public sealed class EditorDocumentStore(
	ProjectTypes types,
	JsonSerializerOptions jsonOptions
) : IEditorDocumentStore
{
	private readonly Dictionary<string, AssetDocument> _assetDocuments = new(
		StringComparer.Ordinal
	);

	private readonly Dictionary<string, PrefabDocument> _prefabDocuments = new(
		StringComparer.Ordinal
	);


	public ErrorOr<AssetDocument> OpenAsset(AssetFile file)
	{
		if (_assetDocuments.TryGetValue(file.FilePath, out var existing)) return existing;

		return AssetDocument
			.Open(file)
			.Then(document =>
			{
				document.AutoSave = true;
				_assetDocuments[file.FilePath] = document;
				return document;
			});
	}


	public ErrorOr<PrefabDocument> OpenPrefab(AssetFile file)
	{
		if (_prefabDocuments.TryGetValue(file.FilePath, out var existing)) return existing;

		return GetOrOpenAsset(file)
			.Then(document =>
			{
				var prefab = new PrefabDocument(document, types, jsonOptions);
				_prefabDocuments[file.FilePath] = prefab;
				return prefab;
			});
	}


	private ErrorOr<AssetDocument> GetOrOpenAsset(AssetFile file)
	{
		if (_assetDocuments.TryGetValue(file.FilePath, out var existing)) return existing;

		return AssetDocument
			.Open(file)
			.Then(document =>
			{
				document.AutoSave = true;
				_assetDocuments[file.FilePath] = document;
				return document;
			});
	}


	public void Invalidate(string filePath)
	{
		var fullPath = Path.GetFullPath(filePath);

		_assetDocuments.Remove(fullPath);
		_assetDocuments.Remove(filePath);
		_prefabDocuments.Remove(fullPath);
		_prefabDocuments.Remove(filePath);
	}


	public void Dispose()
	{
		_assetDocuments.Clear();
		_prefabDocuments.Clear();
	}
}
