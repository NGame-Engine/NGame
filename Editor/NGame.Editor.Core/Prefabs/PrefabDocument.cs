using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using NGame.Assets;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Prefabs;



/// <summary>
/// A prefab asset opened for editing: the entity tree of the file, with the
/// component types of the project behind it.
/// </summary>
public sealed class PrefabDocument
{
	public AssetDocument Document { get; }
	public ProjectTypes Types { get; }
	public JsonSerializerOptions JsonOptions { get; }

	public event Action? StructureChanged;


	public PrefabDocument(
		AssetDocument document,
		ProjectTypes types,
		JsonSerializerOptions jsonOptions
	)
	{
		Document = document;
		Types = types;
		JsonOptions = jsonOptions;
	}


	public Guid Id => ReadId(Document.Root);

	public string Name
	{
		get => Document.Root[PrefabConventions.Name]?.GetValue<string>() ?? "";
		set
		{
			Document.Root[PrefabConventions.Name] = value;
			MarkChanged();
		}
	}


	public IReadOnlyList<PrefabEntity> Entities =>
		ReadEntities(RootChildren, this);


	public PrefabEntity AddEntity(PrefabEntity? parent, string name)
	{
		var children = parent == null
			? RootChildren
			: GetOrAddArray(parent.Node, PrefabConventions.Children);

		var node = CreateEntityNode(name);
		children.Add(node);
		MarkStructureChanged();

		return new PrefabEntity(node, children, this);
	}


	public void MarkChanged() => Document.MarkChanged();


	public void MarkStructureChanged()
	{
		Document.MarkChanged();
		StructureChanged?.Invoke();
	}


	internal JsonObject CreateComponentNode(string discriminator)
	{
		var node = new JsonObject { [AssetConventions.ComponentTypePropertyName] = discriminator };

		var type = Types.FindComponentType(discriminator)?.Type;
		if (type == null) return node;

		var defaults = SerializeDefault(type);
		if (defaults == null) return node;

		foreach (var (name, value) in defaults)
		{
			node[name] = value?.DeepClone();
		}

		return node;
	}


	/// <summary>
	/// A new entity always gets a transform: instantiating a prefab only links a
	/// child to its parent when the child has one, so an entity without it would
	/// silently become a root.
	/// </summary>
	internal JsonObject CreateEntityNode(string name)
	{
		var node = new JsonObject
		{
			[AssetConventions.IdPropertyName] = Guid.NewGuid().ToString(),
			[PrefabConventions.Name] = name,
			[PrefabConventions.Components] = new JsonArray(),
			[PrefabConventions.Children] = new JsonArray()
		};

		node[PrefabConventions.Components]!.AsArray()
			.Add(CreateComponentNode(TransformConventions.Discriminator));

		return node;
	}


	internal static Guid ReadId(JsonObject node) =>
		node[AssetConventions.IdPropertyName] is JsonValue value &&
		value.TryGetValue<string>(out var idString) &&
		Guid.TryParse(idString, out var id)
			? id
			: Guid.Empty;


	internal static JsonArray GetOrAddArray(JsonObject node, string propertyName)
	{
		if (node[propertyName] is JsonArray existing) return existing;

		var array = new JsonArray();
		node[propertyName] = array;
		return array;
	}


	internal static IReadOnlyList<PrefabEntity> ReadEntities(
		JsonArray children,
		PrefabDocument document
	) =>
		children
			.OfType<JsonObject>()
			.Select(node => new PrefabEntity(node, children, document))
			.ToList();


	internal static IReadOnlyList<PrefabComponent> ReadComponents(
		JsonObject entityNode,
		PrefabDocument document
	) =>
		(entityNode[PrefabConventions.Components] as JsonArray ?? [])
		.OfType<JsonObject>()
		.Select(node =>
		{
			var discriminator =
				node[AssetConventions.ComponentTypePropertyName]?.GetValue<string>() ?? "";
			var isRecognized = document.Types.FindComponentType(discriminator) != null;

			return new PrefabComponent(node, discriminator, isRecognized);
		})
		.ToList();


	private JsonArray RootChildren => GetOrAddArray(Document.Root, PrefabConventions.Children);


	private JsonObject? SerializeDefault(Type type)
	{
		try
		{
			var instance = CreateDefault(type);
			return JsonSerializer.SerializeToNode(instance, type, JsonOptions) as JsonObject;
		}
		catch (Exception e) when (e is JsonException or NotSupportedException or MissingMethodException)
		{
			return null;
		}
	}


	private static object CreateDefault(Type type)
	{
		try
		{
			return Activator.CreateInstance(type)!;
		}
		catch (MissingMethodException)
		{
			return RuntimeHelpers.GetUninitializedObject(type);
		}
	}
}
