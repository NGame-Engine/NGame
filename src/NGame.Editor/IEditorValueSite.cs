using System.Text.Json.Nodes;

namespace NGame.Editor;



/// <summary>
/// Accesses one value inside the JSON document the editor is modifying.
/// </summary>
public interface IEditorValueSite
{
	/// <summary>
	/// Reads the current value, or <c>null</c> when the document has none.
	/// </summary>
	JsonNode? Read();


	/// <summary>
	/// Writes <paramref name="value"/> into the document and marks it changed.
	/// </summary>
	void Write(JsonNode? value);
}
