using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using ErrorOr;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Plugins;
using NGame.Editor.Core.Prefabs;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Inspection;



public interface IInspectorSchemaBuilder
{
	EditorElement BuildComponent(PrefabComponent component, Action onChanged);

	EditorElement BuildComponent(
		PrefabDocument document,
		Guid entityId,
		int componentIndex,
		PrefabComponent component
	);

	EditorElement BuildAsset(AssetDocument document, Action? onChanged = null);
}



internal sealed class InspectorSchemaBuilder(
	ProjectTypes types,
	IAssetFileIndex assets,
	JsonSerializerOptions jsonOptions,
	IEditorPluginHost? plugins = null,
	IEditorMutations? mutations = null
) : IInspectorSchemaBuilder
{
	// A number a file carries can be a string, which the game's own
	// converters accept on read.
	private JsonSerializerOptions ReadOptions { get; } = new(jsonOptions)
	{
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
	};


	public EditorElement BuildComponent(PrefabComponent component, Action onChanged) =>
		BuildComponentCore(
			component,
			new EditContext(null, null, null, null, onChanged)
		);


	public EditorElement BuildComponent(
		PrefabDocument document,
		Guid entityId,
		int componentIndex,
		PrefabComponent component
	) =>
		BuildComponentCore(
			component,
			new EditContext(
				document.Document,
				entityId,
				componentIndex,
				component.Discriminator,
				null
			)
		);


	private EditorElement BuildComponentCore(
		PrefabComponent component,
		EditContext context
	)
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
			context,
			[],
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

		var context = mutations == null
			? new EditContext(
				document,
				null,
				null,
				null,
				onChanged ?? (() => document.MarkChanged())
			)
			: new EditContext(document, null, null, null, null);

		return BuildObject(
			document.Root,
			type,
			AssetAttribute.GetName(type),
			context,
			[],
			nameof(Asset.Id)
		);
	}


	private EditorElement BuildObject(
		JsonObject node,
		Type type,
		string label,
		EditContext context,
		JsonPathStep[] path,
		string? skipPropertyName = null
	)
	{
		var defaults = SerializeDefault(type);

		var children = GetEditableProperties(type)
			.Where(x => x.Name != skipPropertyName)
			.Select(property =>
				BuildProperty(node, type, property, defaults, context, path))
			.ToArray();

		return EditorElement.Group(label, children);
	}


	private EditorElement BuildProperty(
		JsonObject node,
		Type ownerType,
		PropertyInfo property,
		JsonObject? defaults,
		EditContext context,
		JsonPathStep[] path
	)
	{
		var current = node[property.Name] ?? defaults?[property.Name];
		var propertyPath = path
			.Append(JsonPathStep.ForProperty(property.Name))
			.ToArray();

		return BuildValue(
			property.PropertyType,
			property.Name,
			current,
			value => AssignProperty(node, ownerType, property, value),
			context,
			propertyPath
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
		EditContext context,
		JsonPathStep[] path
	)
	{
		var underlyingType = Nullable.GetUnderlyingType(valueType) ?? valueType;

		if (IsCustomized(underlyingType))
		{
			return BuildPlugin(underlyingType, label, current, assign, context, path);
		}

		if (typeof(Asset).IsAssignableFrom(valueType))
		{
			return BuildAssetReference(valueType, label, current, assign, context, path);
		}

		if (valueType == typeof(bool) || valueType == typeof(bool?))
		{
			return BuildBool(label, current, assign, context, path);
		}

		if (underlyingType.IsEnum)
		{
			return BuildEnum(valueType, label, current, assign, context, path);
		}

		if (TryGetListElementType(underlyingType, out var elementType))
		{
			return BuildList(label, elementType, current, assign, context, path);
		}

		if (IsScalar(valueType))
		{
			return BuildText(valueType, label, current, assign, context, path);
		}

		return BuildJson(label, current, assign, context, path);
	}


	private EditorElement BuildAssetReference(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		EditContext context,
		JsonPathStep[] path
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
				CommitMutation(
					context,
					path,
					label,
					() => WriteAssetReference(text, assign)
				)
			)
		);
	}


	private EditorElement BuildBool(
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		EditContext context,
		JsonPathStep[] path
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

				return CommitMutation(
					context,
					path,
					label,
					() =>
					{
						assign(newValue);
						return Result.Success;
					}
				);
			})
		);
	}


	private EditorElement BuildEnum(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		EditContext context,
		JsonPathStep[] path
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
				CommitMutation(
					context,
					path,
					label,
					() => WriteScalar(valueType, text, assign)
				)
			),
			options: options
		);
	}


	private EditorElement BuildText(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		EditContext context,
		JsonPathStep[] path
	) =>
		new(
			Guid.NewGuid(),
			EditorElementKind.Text,
			label,
			FormatValue(current, valueType),
			[],
			new ValueUpdater(text =>
				CommitMutation(
					context,
					path,
					label,
					() => WriteScalar(valueType, text, assign),
					CoalesceKey(context, path)
				)
			)
		);


	private EditorElement BuildPlugin(
		Type valueType,
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		EditContext context,
		JsonPathStep[] path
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
					return CommitMutation(
						context,
						path,
						label,
						() =>
						{
							assign(null);
							return Result.Success;
						}
					);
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

				return CommitMutation(
					context,
					path,
					label,
					() =>
					{
						assign(parsed);
						return Result.Success;
					}
				);
			}),
			valueType: valueType
		);


	private EditorElement BuildJson(
		string label,
		JsonNode? current,
		Action<JsonNode?> assign,
		EditContext context,
		JsonPathStep[] path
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

				return CommitMutation(
					context,
					path,
					label,
					() =>
					{
						assign(parsed);
						return Result.Success;
					},
					CoalesceKey(context, path)
				);
			})
		);


	private EditorElement BuildList(
		string label,
		Type elementType,
		JsonNode? current,
		Action<JsonNode?> assign,
		EditContext context,
		JsonPathStep[] path
	)
	{
		var array = current is JsonArray existing
			? existing.DeepClone().AsArray()
			: new JsonArray();
		var attached = false;

		void AttachArray()
		{
			if (attached) return;

			assign(array);
			attached = true;
		}

		ErrorOr<Success> RunMutation(Func<ErrorOr<Success>> mutation) =>
			CommitMutation(
				context,
				path,
				$"Change {label}",
				() =>
				{
					var result = mutation();
					if (result.IsError) return result;

					AttachArray();
					return result;
				}
			);

		EditorElement BuildEntry(int index)
		{
			var item = array[index];
			var recordPath = context.RecordPathOverride ?? path;

			if (IsCustomized(elementType))
			{
				var pluginContext = context with
				{
					OnChanged = () =>
					{
						AttachArray();
						context.OnChanged?.Invoke();
					},
					RecordPathOverride = recordPath,
				};

				return BuildPlugin(
					elementType,
					"",
					item,
					value => array[index] = value,
					pluginContext,
					path
				);
			}

			if (!CanBuildObject(elementType))
			{
				var valueContext = context with
				{
					OnChanged = () =>
					{
						AttachArray();
						context.OnChanged?.Invoke();
					},
					RecordPathOverride = recordPath,
				};

				return BuildValue(
					elementType,
					"",
					item,
					value => array[index] = value,
					valueContext,
					path
				);
			}

			var node =
				item as JsonObject
				?? SerializeDefault(elementType)
				?? [];

			var entryAttached = ReferenceEquals(item, node);
			var objectContext = context with
			{
				OnChanged = () =>
				{
					if (!entryAttached)
					{
						array[index] = node;
						entryAttached = true;
					}

					AttachArray();
					context.OnChanged?.Invoke();
				},
				RecordPathOverride = recordPath,
			};

			return BuildObject(
				node,
				elementType,
				elementType.Name,
				objectContext,
				path
			);
		}

		var operations = new ListEditorOperations(
			array,
			BuildEntry,
			RunMutation,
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



	private ErrorOr<Success> CommitMutation(
		EditContext context,
		JsonPathStep[] path,
		string label,
		Func<ErrorOr<Success>> mutate,
		string? coalesceKey = null
	)
	{
		var recordPath = context.RecordPathOverride ?? path;

		if (context.Document != null && mutations != null)
		{
			var target = new ValueTarget(
				context.EntityId,
				context.ComponentIndex,
				context.ComponentDiscriminator,
				recordPath
			);

			return mutations.SetValue(
				context.Document,
				target,
				$"Change {label}",
				() =>
				{
					var result = mutate();
					if (!result.IsError) context.OnChanged?.Invoke();
					return result;
				},
				coalesceKey
			);
		}

		var legacyResult = mutate();
		if (!legacyResult.IsError) context.OnChanged?.Invoke();
		return legacyResult;
	}


	private string? CoalesceKey(EditContext context, JsonPathStep[] path)
	{
		if (context.Document == null) return null;

		var recordPath = context.RecordPathOverride ?? path;
		var pathKey = string.Join(
			"/",
			recordPath.Select(step =>
				step.Property ?? $"[{step.Index}]")
		);

		return $"{context.Document.Source.FilePath}|{context.EntityId}|" +
			$"{context.ComponentIndex}|{context.ComponentDiscriminator}|{pathKey}";
	}


	private sealed record EditContext(
		AssetDocument? Document,
		Guid? EntityId,
		int? ComponentIndex,
		string? ComponentDiscriminator,
		Action? OnChanged
	)
	{
		public JsonPathStep[]? RecordPathOverride { get; init; }
	}



	private sealed class ListEditorOperations(
		JsonArray array,
		Func<int, EditorElement> buildEntry,
		Func<Func<ErrorOr<Success>>, ErrorOr<Success>> runMutation,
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

			return runMutation(() =>
			{
				while (array.Count > count) array.RemoveAt(array.Count - 1);
				while (array.Count < count) array.Add(createDefault());
				return Result.Success;
			});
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

			return runMutation(() =>
			{
				var item = array[fromIndex];
				array.RemoveAt(fromIndex);
				array.Insert(toIndex, item);
				return Result.Success;
			});
		}
	}



	private static readonly JsonSerializerOptions JsonWriteOptions = new()
	{
		WriteIndented = true,
	};
}
