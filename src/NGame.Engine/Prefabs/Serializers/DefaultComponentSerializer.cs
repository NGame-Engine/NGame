using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using NGame.Engine;

namespace NGame.Prefabs.Serializers;



[RequiresUnreferencedCode("Default JSON serializer is not supported in trimming mode.")]
[RequiresDynamicCode("Default JSON serializer is not supported in trimming mode.")]
internal class DefaultComponentSerializer<TComponent> : IComponentSerializer
{
	private readonly string _discriminator =
		ComponentAttribute.GetDiscriminator(typeof(TComponent));


	public bool CanSerialize(JsonNode jsonNode)
	{
		var typeDiscriminatorNode = jsonNode["$type"];
		if (typeDiscriminatorNode == null) return false;

		var typeDiscriminator = typeDiscriminatorNode.GetValue<string>();
		return typeDiscriminator == _discriminator;
	}


	public object? Deserialize(JsonNode jsonNode) =>
		jsonNode.Deserialize<TComponent>();


	public string Serialize(object obj) =>
		JsonSerializer.Serialize(obj);
}
