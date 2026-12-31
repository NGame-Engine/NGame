using System.Text.Json.Nodes;
using NGame.Assets;

namespace NGame.Editor.Core.Prefabs;



public sealed class PrefabEntity
{
	private readonly JsonArray _owningChildren;
	private readonly PrefabDocument _document;


	internal PrefabEntity(
		JsonObject node,
		JsonArray owningChildren,
		PrefabDocument document
	)
	{
		Node = node;
		_owningChildren = owningChildren;
		_document = document;
	}


	public JsonObject Node { get; }

	public Guid Id => PrefabDocument.ReadId(Node);

	public string Name
	{
		get => Node[PrefabConventions.Name]?.GetValue<string>() ?? "";
		set
		{
			Node[PrefabConventions.Name] = value;
			_document.MarkChanged(Id);
		}
	}


	public IReadOnlyList<PrefabEntity> Children =>
		PrefabDocument.ReadEntities(ChildrenArray, _document);


	public IReadOnlyList<PrefabComponent> Components =>
		PrefabDocument.ReadComponents(Node, _document);


	public PrefabEntity AddChild(string name)
	{
		var children = PrefabDocument.GetOrAddArray(Node, PrefabConventions.Children);
		var child = _document.CreateEntityNode(name);
		children.Add(child);
		_document.MarkStructureChanged();

		return new PrefabEntity(child, children, _document);
	}


	public void Remove()
	{
		_owningChildren.Remove(Node);
		_document.MarkStructureChanged();
	}


	public PrefabComponent AddComponent(string discriminator)
	{
		var component = _document.CreateComponentNode(discriminator);
		PrefabDocument.GetOrAddArray(Node, PrefabConventions.Components).Add(component);
		_document.MarkStructureChanged();

		return new PrefabComponent(
			component,
			discriminator,
			_document.Types.FindComponentType(discriminator) != null
		);
	}


	public void RemoveComponent(PrefabComponent component)
	{
		(Node[PrefabConventions.Components] as JsonArray)?.Remove(component.Node);
		_document.MarkStructureChanged();
	}


	private JsonArray ChildrenArray => Node[PrefabConventions.Children] as JsonArray ?? [];
}
