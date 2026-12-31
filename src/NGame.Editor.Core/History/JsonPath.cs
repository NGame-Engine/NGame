using System.Text.Json.Nodes;

namespace NGame.Editor.Core.History;



public readonly record struct JsonPathStep(string? Property, int? Index)
{
	public static JsonPathStep ForProperty(string property) => new(property, null);
	public static JsonPathStep ForIndex(int index) => new(null, index);
}



public sealed record JsonValueSlot(bool Present, JsonNode? Value)
{
	public static JsonValueSlot Absent { get; } = new(false, null);


	public static JsonValueSlot Of(JsonNode? value) =>
		new(true, value?.DeepClone());
}



public sealed record ValueTarget(
	Guid? EntityId,
	int? ComponentIndex,
	string? ComponentDiscriminator,
	JsonPathStep[] Path
)
{
	public bool Matches(ValueTarget other) =>
		EntityId == other.EntityId &&
		ComponentIndex == other.ComponentIndex &&
		ComponentDiscriminator == other.ComponentDiscriminator &&
		Path.AsSpan().SequenceEqual(other.Path);
}
