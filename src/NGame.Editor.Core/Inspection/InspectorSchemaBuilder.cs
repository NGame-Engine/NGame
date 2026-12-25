using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using ErrorOr;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Plugins;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Inspection;



public interface IInspectorSchemaBuilder
{
	EditorElement BuildComponent(PrefabComponent component, Action onChanged);

	EditorElement BuildAsset(AssetDocument document, Action? onChanged = null);
}



internal sealed class InspectorSchemaBuilder(
	ProjectTypes types,
	IAssetFileIndex assets,
	JsonSerializerOptions jsonOptions,
	IEditorPluginHost? plugins = null
) : IInspectorSchemaBuilder
{
	// A number a file carries can be a string, which the game's own
	// converters accept on read.
	private JsonSerializerOptions ReadOptions { get; } = new(jsonOptions)
	{
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
	};


	public EditorElement BuildComponent(PrefabComponent component, Action onChanged)
	{
		var type = types.FindComponentType(component.Discriminator)?.Type;

		if (type == null)
		{
			return EditorElement.Unsupported(
				$"Unrecognized component '{component.Discriminator}'");
		}

		// The prefab tree is the parent relationship; the ParentId a file carries
		// is overwritten from that tree when the prefab is instantiated.
		var skipPropertyName =
			component.Discriminator == TransformConventions.Discriminator
				? TransformConventions.ParentId
				: null;

		return BuildObject(
			component.Node,
			type,
			ComponentAttribute.GetName(type),
			onChanged,
			skipPropertyName
		);
	}


	public EditorElement BuildAsset(AssetDocument document, Action? onChanged = null)
	{
		var discriminator = document.Root["$asset"]?.GetValue<string>() ?? "";
		var type = types.FindAssetType(discriminator)?.Type;

		if (type == null)
		{
			return EditorElement.Unsupported($"Unrecognized asset '{discriminator}'");
		}

		return BuildObject(
			document.Root,
			type,
			AssetAttribute.GetName(type),
			onChanged ?? document.MarkChanged,
			skipPropertyName: nameof(Asset.Id)
		);
	}


	private EditorElement BuildObject(
		JsonObject node,
		Type type,
		string label,
		Action onChanged,
		string? skipPropertyName = null
	)
	{
		var defaults = SerializeDefault(type);

		var children = GetEditableProperties(type)
			.Where(x => x.Name != skipPropertyName)
			.Select(property => BuildProperty(node, type, property, defaults, onChanged))
			.ToArray();

		return EditorElement.Group(label, children);
	}


	private EditorElement BuildProperty(
		JsonObject node,
		Type ownerType,
		PropertyInfo property,
		JsonObject? defaults,
		Action onChanged
	)
	{
		var current = node[property.Name] ?? defaults?[property.Name];

		return BuildValue(
			property.PropertyType,
			property.Name,
			current,
			value => AssignProperty(node, ownerType, property, value),
			onChanged
		);
	}


	private void AssignProperty(
		JsonObject node,
		Type ownerType,
		PropertyInfo property,
		JsonNode? value
	)
	{
		if (IsOmittedValue(node, ownerType, property, value))
		{
			node.Remove(property.Name);
			return;
		}

		node[property.Name] = value;
	}


	private bool IsOmittedValue(
		JsonObject node,
		Type ownerType,
		PropertyInfo property,
		JsonNode? value
	)
	{
		try
		{
			var candidate = node.DeepClone().AsObject();
			candidate.Remove(property.Name);

			var instance = candidate.Deserialize(ownerType, jsonOptions);
			if (instance == null) return false;

			var omitted = JsonSerializer.SerializeToNode(
				property.GetValue(instance),
				property.PropertyType,
				jsonOptions
			);

			var intendedInstance = value?.Deserialize(property.PropertyType, ReadOptions);
			var intended = JsonSerializer.SerializeToNode(
				intendedInstance,
				property.PropertyType,
				jsonOptions
			);

			return JsonNode.DeepEquals(omitted, intended);
		}
		catch (Exception)
		{
			return false;
		}
	}


	private EditorElement BuildValue(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	)
	{
		var underlyingType = Nullable.GetUnderlyingType(valueType) ?? valueType;

		if (IsCustomized(underlyingType))
		{
			return BuildPlugin(underlyingType, label, current, assign, onChanged);
		}

		if (typeof(Asset).IsAssignableFrom(valueType))
		{
			return BuildAssetReference(valueType, label, current, assign, onChanged);
		}

		if (valueType == typeof(bool) || valueType == typeof(bool?))
		{
			return BuildBool(label, current, assign, onChanged);
		}

		if (underlyingType.IsEnum)
		{
			return BuildEnum(valueType, label, current, assign, onChanged);
		}

		if (TryGetListElementType(underlyingType, out var elementType))
		{
			return BuildList(label, elementType, current, assign, onChanged);
		}

		if (IsScalar(valueType))
		{
			return BuildText(valueType, label, current, assign, onChanged);
		}

		return BuildJson(label, current, assign, onChanged);
	}


	private EditorElement BuildAssetReference(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	)
	{
		var info = ReadAssetReference(valueType, current);

		return new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.AssetReference,
			label,
			JsonSerializer.Serialize(info),
			[],
			new ValueUpdater(text =>
				WriteAssetReference(text, assign)
					.ThenDo(_ => onChanged())
			)
		);
	}


	private EditorElement BuildBool(
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	)
	{
		var value = current is JsonValue jsonValue &&
					jsonValue.TryGetValue<bool>(out var parsed) &&
					parsed;

		return new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.Bool,
			label,
			value.ToString(),
			[],
			new ValueUpdater(text =>
			{
				if (!bool.TryParse(text, out var newValue))
				{
					return Error.Failure($"Unable to parse bool '{text}'");
				}

				assign(newValue);
				onChanged();
				return Result.Success;
			})
		);
	}


	private EditorElement BuildEnum(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	)
	{
		var underlyingType = Nullable.GetUnderlyingType(valueType) ?? valueType;
		var options = Enum.GetValues(underlyingType)
			.Cast<object>()
			.Select(x => x.ToString()!)
			.Distinct()
			.ToArray();

		return new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.Enum,
			label,
			FormatValue(current, valueType),
			[],
			new ValueUpdater(text =>
				WriteScalar(valueType, text, assign)
					.ThenDo(_ => onChanged())
			),
			options: options
		);
	}


	private EditorElement BuildText(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	) =>
		new(
			Guid.NewGuid(),
			EditorElementKind.Text,
			label,
			FormatValue(current, valueType),
			[],
			new ValueUpdater(text =>
				WriteScalar(valueType, text, assign)
					.ThenDo(_ => onChanged())
			)
		);


	private EditorElement BuildPlugin(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	) =>
		new(
			Guid.NewGuid(),
			EditorElementKind.Plugin,
			label,
			current?.ToJsonString(),
			[],
			new ValueUpdater(text =>
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					assign(null);
					onChanged();
					return Result.Success;
				}

				JsonNode? parsed;
				try
				{
					parsed = JsonNode.Parse(text);
				}
				catch (JsonException e)
				{
					return Error.Failure($"Invalid JSON for '{label}'", e.Message);
				}

				assign(parsed);
				onChanged();
				return Result.Success;
			}),
			valueType: valueType
		);


	private EditorElement BuildJson(
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	) =>
		new(
			Guid.NewGuid(),
			EditorElementKind.Json,
			$"{label} (JSON)",
			current?.ToJsonString(JsonWriteOptions),
			[],
			new ValueUpdater(text =>
			{
				JsonNode? parsed;
				try
				{
					parsed = string.IsNullOrWhiteSpace(text)
						? null
						: JsonNode.Parse(text);
				}
				catch (JsonException e)
				{
					return Error.Failure(
						$"Invalid JSON for '{label}'",
						e.Message
					);
				}

				assign(parsed);
				onChanged();
				return Result.Success;
			})
		);


	private EditorElement BuildList(
		string label,
		Type elementType,
		JsonNode? current,
		Action<JsonNode?> assign,
		Action onChanged
	)
	{
		var array = current is JsonArray existing
			? existing.DeepClone().AsArray()
			: new JsonArray();
		var attached = false;

		void Commit()
		{
			if (!attached)
			{
				assign(array);
				attached = true;
			}

			onChanged();
		}

		EditorElement BuildEntry(int index)
		{
			var item = array[index];

			if (IsCustomized(elementType))
			{
				return BuildPlugin(
					elementType,
					"",
					item,
					value => array[index] = value,
					Commit
				);
			}

			if (!CanBuildObject(elementType))
			{
				return BuildValue(
					elementType,
					"",
					item,
					value => array[index] = value,
					Commit
				);
			}

			var node =
				item as JsonObject
				?? SerializeDefault(elementType)
				?? [];

			var entryAttached = ReferenceEquals(item, node);

			void OnEntryChanged()
			{
				if (!entryAttached)
				{
					array[index] = node;
					entryAttached = true;
				}

				Commit();
			}

			return BuildObject(node, elementType, elementType.Name, OnEntryChanged);
		}

		var operations = new ListEditorOperations(
			array,
			BuildEntry,
			Commit,
			() => CreateDefaultNode(elementType)
		);

		return new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.List,
			label,
			array.Count.ToString(),
			operations.BuildEntries(),
			null,
			operations
		);
	}


	private AssetReferenceInfo ReadAssetReference(Type propertyType, JsonNode? current)
	{
		var discriminator = AssetAttribute.GetDiscriminator(propertyType);
		var typeName = AssetAttribute.GetName(propertyType);

		var id = current is JsonObject reference &&
				 reference["Id"] is JsonValue idValue &&
				 idValue.TryGetValue<string>(out var idString) &&
				 Guid.TryParse(idString, out var parsedId)
			? parsedId
			: (Guid?)null;

		return new AssetReferenceInfo
		{
			Discriminator = discriminator,
			TypeName = typeName,
			Id = id,
			FilePath = id == null ? null : assets.TryGetById(id.Value)?.FilePath,
		};
	}


	private ErrorOr<Success> WriteAssetReference(
		string? text,
		Action<JsonNode?> assign
	)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			assign(null);
			return Result.Success;
		}

		AssetReferenceInfo? info;
		try
		{
			info = JsonSerializer.Deserialize<AssetReferenceInfo>(text);
		}
		catch (JsonException e)
		{
			return Error.Failure("Invalid asset reference", e.Message);
		}

		if (info?.Id == null)
		{
			assign(null);
			return Result.Success;
		}

		assign(new JsonObject
		{
			["$asset"] = info.Discriminator,
			["Id"] = info.Id.Value.ToString(),
		});

		return Result.Success;
	}


	private ErrorOr<Success> WriteScalar(
		Type propertyType,
		string? text,
		Action<JsonNode?> assign
	)
	{
		if (text == null)
		{
			assign(null);
			return Result.Success;
		}

		var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

		if (underlyingType.IsEnum && !long.TryParse(text, out _))
		{
			if (!Enum.TryParse(underlyingType, text, true, out var enumValue))
			{
				return Error.Failure($"'{text}' is not a value of {underlyingType.Name}");
			}

			assign(JsonSerializer.SerializeToNode(enumValue, underlyingType,
				jsonOptions));
			return Result.Success;
		}

		try
		{
			var value = JsonValue.Create(text).Deserialize(propertyType,
				ReadOptions);
			assign(JsonSerializer.SerializeToNode(value, propertyType, jsonOptions));
			return Result.Success;
		}
		catch (Exception e) when (e is JsonException or FormatException
									  or NotSupportedException)
		{
			return Error.Failure($"Unable to parse '{text}' as {propertyType.Name}",
				e.Message);
		}
	}


	private JsonObject? SerializeDefault(Type type)
	{
		return CreateDefaultNode(type) as JsonObject;
	}


	private JsonNode? CreateDefaultNode(Type type)
	{
		try
		{
			var instance = CreateDefault(type);
			return JsonSerializer.SerializeToNode(instance, type, jsonOptions);
		}
		catch (Exception e) when (e is JsonException or NotSupportedException
									  or MissingMethodException)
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


	private static IEnumerable<PropertyInfo> GetEditableProperties(Type type) =>
		type
			.GetProperties(BindingFlags.Public | BindingFlags.Instance)
			.Where(x =>
				x is { CanRead: true, CanWrite: true } &&
				x.GetIndexParameters().Length == 0 &&
				x.GetCustomAttribute<JsonIgnoreAttribute>() == null
			);


	private bool IsScalar(Type type)
	{
		var underlyingType = Nullable.GetUnderlyingType(type) ?? type;

		if (underlyingType == typeof(string) ||
			underlyingType.IsPrimitive ||
			underlyingType.IsEnum)
		{
			return true;
		}

		try
		{
			// Whether a type is a single value is the game's converters' call, not
			// something the type alone answers.
			return JsonSerializer.SerializeToNode(
				CreateDefault(underlyingType),
				underlyingType,
				jsonOptions
			) is JsonValue;
		}
		catch (Exception e) when (e is JsonException or NotSupportedException
									  or MissingMethodException)
		{
			return false;
		}
	}


	private bool IsCustomized(Type type) => plugins?.IsCustomized(type) == true;


	private bool CanBuildObject(Type type)
	{
		var underlyingType = Nullable.GetUnderlyingType(type) ?? type;

		if (typeof(Asset).IsAssignableFrom(underlyingType) ||
			IsScalar(underlyingType) ||
			TryGetListElementType(underlyingType, out _))
		{
			return false;
		}

		return GetEditableProperties(underlyingType).Any();
	}


	private static bool TryGetListElementType(Type type, out Type elementType)
	{
		elementType = null!;

		if (type == typeof(string)) return false;

		if (type.IsArray)
		{
			var arrayElementType = type.GetElementType();
			if (arrayElementType == null) return false;

			elementType = arrayElementType;
			return true;
		}

		if (typeof(IDictionary).IsAssignableFrom(type)) return false;

		var candidates = type.IsGenericType
			? type.GetInterfaces().Prepend(type).ToArray()
			: type.GetInterfaces();

		if (candidates.Any(x =>
				x.IsGenericType &&
				(x.GetGenericTypeDefinition() == typeof(IDictionary<,>) ||
				 x.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>))
			))
		{
			return false;
		}

		var enumerable = candidates.FirstOrDefault(x =>
			x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));

		if (enumerable == null) return false;

		elementType = enumerable.GetGenericArguments()[0];
		return true;
	}


	private static string? FormatValue(JsonNode? node, Type propertyType)
	{
		var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

		if (!underlyingType.IsEnum || node is not JsonValue value)
		{
			return FormatScalar(node);
		}

		if (value.TryGetValue<int>(out var number))
		{
			return Enum.ToObject(underlyingType, number).ToString();
		}

		if (value.TryGetValue<string>(out var text) &&
			long.TryParse(text, out var parsed))
		{
			return Enum.ToObject(underlyingType, parsed).ToString();
		}

		return FormatScalar(node);
	}


	private static string? FormatScalar(JsonNode? node) =>
		node is JsonValue value && value.TryGetValue<string>(out var text)
			? text
			: node?.ToJsonString();



	private sealed class ListEditorOperations(
		JsonArray array,
		Func<int, EditorElement> buildEntry,
		Action commit,
		Func<JsonNode?> createDefault
	) : IListEditorOperations
	{
		public int Count => array.Count;


		public EditorElement[] BuildEntries() =>
			Enumerable.Range(0, array.Count).Select(buildEntry).ToArray();


		public ErrorOr<Success> SetCount(int count)
		{
			if (count < 0)
			{
				return Error.Failure($"List size cannot be negative: {count}");
			}

			if (count == array.Count) return Result.Success;

			while (array.Count > count) array.RemoveAt(array.Count - 1);
			while (array.Count < count) array.Add(createDefault());

			commit();
			return Result.Success;
		}


		public ErrorOr<Success> Move(int fromIndex, int toIndex)
		{
			if (fromIndex < 0 || fromIndex >= array.Count)
			{
				return Error.Failure(
					$"Invalid source index {fromIndex} for list of {array.Count}");
			}

			if (toIndex < 0 || toIndex >= array.Count)
			{
				return Error.Failure(
					$"Invalid target index {toIndex} for list of {array.Count}");
			}

			if (fromIndex == toIndex) return Result.Success;

			var item = array[fromIndex];
			array.RemoveAt(fromIndex);
			array.Insert(toIndex, item);
			commit();
			return Result.Success;
		}
	}



	private static readonly JsonSerializerOptions JsonWriteOptions = new()
	{
		WriteIndented = true,
	};
}
