using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using ErrorOr;
using NGame.Assets;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Documents;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Prefabs;



public sealed class PrefabDocument(
	AssetDocument document,
	ProjectTypes types,
	JsonSerializerOptions jsonOptions
)
{
	public AssetDocument Document { get; } = document;
	public ProjectTypes Types { get; } = types;
	public JsonSerializerOptions JsonOptions { get; } = jsonOptions;

	public event Action? StructureChanged;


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


	public ErrorOr<IReadOnlyList<PrefabEntity>> Validate()
	{
		var entities = new List<PrefabEntity>();
		CollectEntities(Entities, entities);

		// A missing id carries no meaning in the file yet, so a generated one
		// cannot clash with anything that references it. An id that is present
		// may already be referenced, so it is reported instead of replaced.
		var assignedIds = new List<PrefabEntity>();

		foreach (var entity in entities.Where(x => x.Node[AssetConventions.IdPropertyName] == null))
		{
			entity.Node[AssetConventions.IdPropertyName] = Guid.NewGuid().ToString();
			MarkChanged();
			assignedIds.Add(entity);
		}

		var errors = new List<Error>();

		errors.AddRange(
			entities
				.Where(x => x.Id == Guid.Empty)
				.Select(x =>
					Error.Validation(
						"Prefab.InvalidEntityId",
						$"The entity {DescribeName(x)} has an invalid id"
					)
				)
		);

		errors.AddRange(
			entities
				.Where(x => x.Id != Guid.Empty)
				.GroupBy(x => x.Id)
				.Where(x => x.Count() > 1)
				.Select(x =>
					Error.Validation(
						"Prefab.DuplicateEntityId",
						$"The entity id '{ReadIdText(x.First())}' is used {x.Count()} times: {DescribeNames(x)}"
					)
				)
		);

		if (errors.Count > 0) return errors;

		return assignedIds;
	}


	private static void CollectEntities(
		IEnumerable<PrefabEntity> entities,
		List<PrefabEntity> collected
	)
	{
		foreach (var entity in entities)
		{
			collected.Add(entity);
			CollectEntities(entity.Children, collected);
		}
	}


	private static string ReadIdText(PrefabEntity entity) =>
		entity.Node[AssetConventions.IdPropertyName] is JsonValue value &&
		value.TryGetValue<string>(out var text)
			? text
			: "";


	private static string DescribeName(PrefabEntity entity) =>
		string.IsNullOrEmpty(entity.Name) ? "(unnamed)" : $"'{entity.Name}'";


	private static string DescribeNames(IEnumerable<PrefabEntity> entities) =>
		string.Join(", ", entities.Select(DescribeName));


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


	internal void MarkChanged(Guid? entityId) =>
		Document.MarkChanged(DocumentChange.Value(entityId));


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


	internal JsonObject CreateEntityNode(string name)
	{
		var node = new JsonObject
		{
			[AssetConventions.IdPropertyName] = Guid.NewGuid().ToString(),
			[PrefabConventions.Name] = name,
			[PrefabConventions.Components] = new JsonArray(),
			[PrefabConventions.Children] = new JsonArray(),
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
