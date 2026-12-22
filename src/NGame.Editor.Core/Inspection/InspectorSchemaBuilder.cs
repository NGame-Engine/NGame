using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using ErrorOr;
using NGame.Editor.Core.Assets;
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
	JsonSerializerOptions jsonOptions
) : IInspectorSchemaBuilder
{
	// A number a file carries can be a string, which the game's own
	// converters accept on read.
	private JsonSerializerOptions ReadOptions { get; } = new(jsonOptions)
	{
		NumberHandling = JsonNumberHandling.AllowReadingFromString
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
			.Select(property => BuildProperty(node, property, defaults, onChanged))
			.ToArray();

		return EditorElement.Group(label, children);
	}


	private EditorElement BuildProperty(
		JsonObject node,
		PropertyInfo property,
		JsonObject? defaults,
		Action onChanged
	)
	{
		var propertyType = property.PropertyType;
		var current = node[property.Name] ?? defaults?[property.Name];

		if (typeof(Asset).IsAssignableFrom(propertyType))
		{
			return BuildAssetReference(node, property, current, onChanged);
		}

		if (propertyType == typeof(bool) || propertyType == typeof(bool?))
		{
			return BuildBool(node, property, current, onChanged);
		}

		var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

		// Editor.Core only references Contracts, so engine types are matched by name.
		if (underlyingType == typeof(Vector2) || underlyingType.FullName == "NGame.Engine.IntVector2")
		{
			return BuildVector(node, property, current, onChanged, EditorElementKind.Vector2, "0;0");
		}

		if (underlyingType == typeof(Vector3) || underlyingType.FullName == "NGame.Engine.IntVector3")
		{
			return BuildVector(node, property, current, onChanged, EditorElementKind.Vector3, "0;0;0");
		}

		if (underlyingType == typeof(Vector4) || underlyingType.FullName == "NGame.Engine.IntVector4")
		{
			return BuildVector(node, property, current, onChanged, EditorElementKind.Vector4, "0;0;0;0");
		}

		if (IsScalar(propertyType))
		{
			return BuildText(node, property, current, onChanged);
		}


		return BuildJson(node, property, current, onChanged);
	}


	private EditorElement BuildAssetReference(
		JsonObject node,
		PropertyInfo property,
		JsonNode? current,
		Action onChanged
	)
	{
		var info = ReadAssetReference(property.PropertyType, current);
		var label = property.Name;

		return new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.AssetReference,
			label,
			JsonSerializer.Serialize(info),
			[],
			new ValueUpdater(text =>
				WriteAssetReference(node, property.Name, text)
					.ThenDo(_ => onChanged())
			)
		);
	}


	private EditorElement BuildBool(
		JsonObject node,
		PropertyInfo property,
		JsonNode? current,
		Action onChanged
	)
	{
		var value = current is JsonValue jsonValue &&
					jsonValue.TryGetValue<bool>(out var parsed) &&
					parsed;

		return new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.Bool,
			property.Name,
			value.ToString(),
			[],
			new ValueUpdater(text =>
			{
				if (!bool.TryParse(text, out var newValue))
				{
					return Error.Failure($"Unable to parse bool '{text}'");
				}

				node[property.Name] = newValue;
				onChanged();
				return Result.Success;
			})
		);
	}


	private EditorElement BuildText(
		JsonObject node,
		PropertyInfo property,
		JsonNode? current,
		Action onChanged
	) =>
		new(
			Guid.NewGuid(),
			EditorElementKind.Text,
			property.Name,
			FormatValue(current, property.PropertyType),
			[],
			new ValueUpdater(text =>
				WriteScalar(node, property.Name, property.PropertyType, text)
					.ThenDo(_ => onChanged())
			)
		);


	private EditorElement BuildVector(
		JsonObject node,
		PropertyInfo property,
		JsonNode? current,
		Action onChanged,
		EditorElementKind kind,
		string defaultValue
	) =>
		new(
			Guid.NewGuid(),
			kind,
			property.Name,
			FormatScalar(current) ?? defaultValue,
			[],
			new ValueUpdater(text =>
				WriteScalar(node, property.Name, property.PropertyType, text)
					.ThenDo(_ => onChanged())
			)
		);


	private EditorElement BuildJson(
		JsonObject node,
		PropertyInfo property,
		JsonNode? current,
		Action onChanged
	) =>
		new(
			Guid.NewGuid(),
			EditorElementKind.Json,
			$"{property.Name} (JSON)",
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
						$"Invalid JSON for '{property.Name}'",
						e.Message
					);
				}

				node[property.Name] = parsed;
				onChanged();
				return Result.Success;
			})
		);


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
			FilePath = id == null ? null : assets.TryGetById(id.Value)?.FilePath
		};
	}


	private ErrorOr<Success> WriteAssetReference(
		JsonObject node,
		string propertyName,
		string? text
	)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			node[propertyName] = null;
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
			node[propertyName] = null;
			return Result.Success;
		}

		node[propertyName] = new JsonObject
		{
			["$asset"] = info.Discriminator,
			["Id"] = info.Id.Value.ToString()
		};

		return Result.Success;
	}


	private ErrorOr<Success> WriteScalar(
		JsonObject node,
		string propertyName,
		Type propertyType,
		string? text
	)
	{
		if (text == null)
		{
			node[propertyName] = null;
			return Result.Success;
		}

		var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

		if (underlyingType.IsEnum && !long.TryParse(text, out _))
		{
			if (!Enum.TryParse(underlyingType, text, true, out var enumValue))
			{
				return Error.Failure($"'{text}' is not a value of {underlyingType.Name}");
			}

			node[propertyName] =
				JsonSerializer.SerializeToNode(enumValue, underlyingType, jsonOptions);
			return Result.Success;
		}

		try
		{
			var value = JsonSerializer.Deserialize(JsonValue.Create(text), propertyType,
				ReadOptions);
			node[propertyName] =
				JsonSerializer.SerializeToNode(value, propertyType, jsonOptions);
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
		try
		{
			var instance = CreateDefault(type);
			return JsonSerializer.SerializeToNode(instance, type, jsonOptions) as
				JsonObject;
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


	private static string? FormatValue(JsonNode? node, Type propertyType)
	{
		var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

		if (underlyingType.IsEnum && node is JsonValue value)
		{
			if (value.TryGetValue<int>(out var number))
			{
				return Enum.ToObject(underlyingType, number).ToString();
			}

			if (value.TryGetValue<string>(out var text) &&
				long.TryParse(text, out var parsed))
			{
				return Enum.ToObject(underlyingType, parsed).ToString();
			}
		}

		return FormatScalar(node);
	}


	private static string? FormatScalar(JsonNode? node) =>
		node is JsonValue value && value.TryGetValue<string>(out var text)
			? text
			: node?.ToJsonString();


	private static readonly JsonSerializerOptions JsonWriteOptions = new()
	{
		WriteIndented = true
	};
}
