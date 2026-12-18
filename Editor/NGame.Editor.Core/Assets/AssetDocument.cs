using System.Text.Json;
using System.Text.Json.Nodes;
using NGame.Editor.Core.Results;

namespace NGame.Editor.Core.Assets;



/// <summary>
/// An asset sidecar opened for editing. The JSON stays the source of truth, so
/// properties the editor does not know survive a save untouched.
/// </summary>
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

	/// <summary>
	/// Raised whenever an edit changed the document, before it is saved.
	/// </summary>
	public event Action? Changed;


	private AssetDocument(AssetFile file, JsonObject root)
	{
		Source = file;
		Root = root;
	}


	public static Result<AssetDocument> Open(AssetFile file) =>
		Result.Try(() =>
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


	public Result Save()
	{
		var result = Result.Try(() =>
		{
			var json = Root.ToJsonString(WriteOptions);
			var temporaryPath = $"{Source.FilePath}_TEMP";

			File.WriteAllText(temporaryPath, json);
			File.Move(temporaryPath, Source.FilePath, true);

			return Result.Success();
		});

		if (result.HasError) return result;

		IsDirty = false;
		Saved?.Invoke();

		return result;
	}
}
