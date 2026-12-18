using System.Text.Json.Nodes;

namespace NGameEditor.Core.Prefabs;



/// <summary>
/// A component of a prefab entity. An unrecognized component keeps its JSON, so
/// a project that the editor cannot fully load still opens without data loss.
/// </summary>
public sealed record PrefabComponent(
	JsonObject Node,
	string Discriminator,
	bool IsRecognized
);
