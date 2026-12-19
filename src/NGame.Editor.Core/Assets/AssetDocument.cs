using System.Text.Json;
using System.Text.Json.Nodes;
using ErrorOr;
using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Assets;



public sealed class AssetDocument
{
	private static readonly JsonSerializerOptions WriteOptions = new()
	{
		WriteIndented = true
	};


	public AssetFile Source { get; }
	public JsonObject Root { get; }
	public bool IsDirty { get; private set; }

	public event Action? Saved;

	public event Action? Changed;


	private AssetDocument(AssetFile file, JsonObject root)
	{
		Source = file;
		Root = root;
	}


	public static ErrorOr<AssetDocument> Open(AssetFile file) =>
		EditorResult.Try(() =>
		{
			var node = JsonNode.Parse(File.ReadAllText(file.FilePath));

			return node is JsonObject root
				? new AssetDocument(file, root)
				: throw new InvalidOperationException(
					$"Asset file '{file.FilePath}' is not a JSON object."
				);
		});


	public void MarkChanged()
	{
		IsDirty = true;
		Changed?.Invoke();
	}


	public ErrorOr<Success> Save()
	{
		var result = EditorResult.Try(() =>
		{
			var json = Root.ToJsonString(WriteOptions);
			var temporaryPath = $"{Source.FilePath}_TEMP";

			File.WriteAllText(temporaryPath, json);
			File.Move(temporaryPath, Source.FilePath, true);

			return Result.Success;
		});

		if (result.IsError) return result;

		IsDirty = false;
		Saved?.Invoke();

		return result;
	}
}
