using System.Text.Json.Nodes;
using NGame.Assets;

namespace NGame.Editor.Core.Prefabs;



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
		get => _node[PrefabConventions.Name]?.GetValue<string>() ?? "";
		set
		{
			_node[PrefabConventions.Name] = value;
			_document.MarkChanged();
		}
	}


	public IReadOnlyList<PrefabEntity> Children =>
		PrefabDocument.ReadEntities(ChildrenArray, _document);


	public IReadOnlyList<PrefabComponent> Components =>
		PrefabDocument.ReadComponents(_node, _document);


	public PrefabEntity AddChild(string name)
	{
		var children = PrefabDocument.GetOrAddArray(_node, PrefabConventions.Children);
		var child = _document.CreateEntityNode(name);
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
		PrefabDocument.GetOrAddArray(_node, PrefabConventions.Components).Add(component);
		_document.MarkStructureChanged();

		return new PrefabComponent(
			component,
			discriminator,
			_document.Types.FindComponentType(discriminator) != null
		);
	}


	public void RemoveComponent(PrefabComponent component)
	{
		(_node[PrefabConventions.Components] as JsonArray)?.Remove(component.Node);
		_document.MarkStructureChanged();
	}


	private JsonArray ChildrenArray => _node[PrefabConventions.Children] as JsonArray ?? [];
}
