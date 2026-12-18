using System.Text.Json.Nodes;

namespace NGameEditor.Core.Prefabs;



/// <summary>
/// One entity of a prefab. It is a view on the JSON of the prefab file, so
/// editing it edits the file.
/// </summary>
public sealed class PrefabEntity
{
	private readonly JsonObject _node;
	private readonly JsonArray _owningChildren;
	private readonly PrefabDocument _document;


	internal PrefabEntity(
		JsonObject node,
		JsonArray owningChildren,
		PrefabDocument document
	)
	{
		_node = node;
		_owningChildren = owningChildren;
		_document = document;
	}


	public JsonObject Node => _node;

	public Guid Id => PrefabDocument.ReadId(_node);

	public string Name
	{
		get => _node["Name"]?.GetValue<string>() ?? "";
		set
		{
			_node["Name"] = value;
			_document.MarkChanged();
		}
	}


	public IReadOnlyList<PrefabEntity> Children =>
		PrefabDocument.ReadEntities(ChildrenArray, _document);


	public IReadOnlyList<PrefabComponent> Components =>
		PrefabDocument.ReadComponents(_node, _document);


	public PrefabEntity AddChild(string name)
	{
		var children = PrefabDocument.GetOrAddArray(_node, "Children");
		var child = PrefabDocument.CreateEntityNode(name);
		children.Add(child);
		_document.MarkStructureChanged();

		return new PrefabEntity(child, children, _document);
	}


	public void Remove()
	{
		_owningChildren.Remove(_node);
		_document.MarkStructureChanged();
	}


	public PrefabComponent AddComponent(string discriminator)
	{
		var component = _document.CreateComponentNode(discriminator);
		PrefabDocument.GetOrAddArray(_node, "Components").Add(component);
		_document.MarkStructureChanged();

		return new PrefabComponent(
			component,
			discriminator,
			_document.Types.FindComponentType(discriminator) != null
		);
	}


	public void RemoveComponent(PrefabComponent component)
	{
		(_node["Components"] as JsonArray)?.Remove(component.Node);
		_document.MarkStructureChanged();
	}


	private JsonArray ChildrenArray => _node["Children"] as JsonArray ?? [];
}
