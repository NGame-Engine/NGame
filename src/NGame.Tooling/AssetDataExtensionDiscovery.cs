using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using NGame.Engine;

namespace NGame.Tooling;



public sealed record AssetDataExtensionEntry(string Extension, string Discriminator);



// Reads asset data file extension declarations from compiled assemblies without
// loading or running them. The current assembly and the referenced assemblies
// are both searched.
public static class AssetDataExtensionDiscovery
{
	private const string AssetAttributeName = "NGame.Engine.AssetAttribute";
	private const string AssetDataExtensionAttributeName =
		"NGame.Engine.AssetDataExtensionAttribute";

	private static readonly AttributeTypeProvider TypeProvider = new();


	public static IReadOnlyList<AssetDataExtensionEntry> Discover(
		string assemblyPath,
		IEnumerable<string> referenceAssemblyPaths
	)
	{
		var assemblyPaths = new List<string>();
		var seenPaths = new HashSet<string>(StringComparer.Ordinal);

		AddAssemblyPath(assemblyPaths, seenPaths, assemblyPath);

		foreach (var referencePath in referenceAssemblyPaths
					 .Where(x => !string.IsNullOrWhiteSpace(x))
					 .OrderBy(x => Path.GetFullPath(x), StringComparer.Ordinal))
		{
			AddAssemblyPath(assemblyPaths, seenPaths, referencePath);
		}

		var declarations = new List<AssetDataExtensionDeclaration>();

		foreach (var path in assemblyPaths)
		{
			ReadDeclarations(path, declarations);
		}

		return BuildMap(declarations)
			.Select(x => new AssetDataExtensionEntry(x.Key, x.Value))
			.OrderBy(x => x.Extension, StringComparer.Ordinal)
			.ToList();
	}


	internal static IReadOnlyDictionary<string, string> BuildMap(
		IEnumerable<AssetDataExtensionDeclaration> declarations
	)
	{
		var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		var owners = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		foreach (var declaration in declarations)
		{
			if (!AssetDataExtensions.TryNormalize(declaration.Extension, out var normalized))
			{
				throw new InvalidOperationException(
					$"{declaration.Owner} declares invalid asset data file " +
					$"extension '{declaration.Extension}'"
				);
			}

			if (string.IsNullOrWhiteSpace(declaration.Discriminator))
			{
				throw new InvalidOperationException(
					$"{declaration.Owner} declares asset data file extension " +
					$"'{normalized}' without a discriminator"
				);
			}

			if (result.ContainsKey(normalized))
			{
				throw new InvalidOperationException(
					$"Asset data file extension '{normalized}' is declared by both " +
					$"{owners[normalized]} and {declaration.Owner}"
				);
			}

			result[normalized] = declaration.Discriminator;
			owners[normalized] = declaration.Owner;
		}

		return result;
	}


	private static void AddAssemblyPath(
		List<string> paths,
		HashSet<string> seenPaths,
		string path
	)
	{
		var fullPath = Path.GetFullPath(path);
		if (seenPaths.Add(fullPath)) paths.Add(fullPath);
	}


	private static void ReadDeclarations(
		string assemblyPath,
		List<AssetDataExtensionDeclaration> declarations
	)
	{
		if (!File.Exists(assemblyPath))
		{
			throw new FileNotFoundException(
				$"Assembly '{assemblyPath}' was not found.",
				assemblyPath
			);
		}

		try
		{
			using var stream = File.OpenRead(assemblyPath);
			using var peReader = new PEReader(stream);
			var reader = peReader.GetMetadataReader();
			var assemblyName = reader.GetString(reader.GetAssemblyDefinition().Name);

			ReadAssemblyDeclarations(reader, assemblyName, declarations);
			ReadTypeDeclarations(reader, assemblyName, declarations);
		}
		catch (Exception e) when (e is BadImageFormatException or InvalidOperationException)
		{
			throw new InvalidOperationException(
				$"Unable to read asset metadata from '{assemblyPath}': {e.Message}",
				e
			);
		}
	}


	private static void ReadAssemblyDeclarations(
		MetadataReader reader,
		string assemblyName,
		List<AssetDataExtensionDeclaration> declarations
	)
	{
		foreach (var attributeHandle in reader
					 .GetAssemblyDefinition()
					 .GetCustomAttributes())
		{
			var attribute = reader.GetCustomAttribute(attributeHandle);
			var attributeTypeName = GetAttributeTypeName(reader, attribute);
			if (attributeTypeName != AssetDataExtensionAttributeName) continue;

			var values = attribute.DecodeValue(TypeProvider).FixedArguments;
			if (values.Length < 2) continue;

			var extension = values[0].Value as string;
			var discriminator = values[1].Value as string;

			declarations.Add(
				new AssetDataExtensionDeclaration(
					extension ?? "",
					discriminator,
					$"assembly '{assemblyName}'"
				)
			);
		}
	}


	private static void ReadTypeDeclarations(
		MetadataReader reader,
		string assemblyName,
		List<AssetDataExtensionDeclaration> declarations
	)
	{
		foreach (var typeHandle in reader.TypeDefinitions)
		{
			var type = reader.GetTypeDefinition(typeHandle);
			if ((type.Attributes & TypeAttributes.Abstract) != 0) continue;

			AssetAttributeData? assetAttribute = null;

			foreach (var attributeHandle in type.GetCustomAttributes())
			{
				var attribute = reader.GetCustomAttribute(attributeHandle);
				var attributeTypeName = GetAttributeTypeName(reader, attribute);
				if (attributeTypeName != AssetAttributeName) continue;

				assetAttribute = ReadAssetAttribute(attribute);
				break;
			}

			if (assetAttribute == null || assetAttribute.DataExtensions.Count == 0) continue;

			var typeName = GetTypeDefinitionFullName(reader, typeHandle);
			var discriminator = assetAttribute.Discriminator ?? typeName;

			foreach (var extension in assetAttribute.DataExtensions)
			{
				declarations.Add(
					new AssetDataExtensionDeclaration(
						extension,
						discriminator,
						$"asset type '{typeName}' in assembly '{assemblyName}'"
					)
				);
			}
		}
	}


	private static AssetAttributeData ReadAssetAttribute(CustomAttribute attribute)
	{
		var decoded = attribute.DecodeValue(TypeProvider);
		string? discriminator = null;
		var dataExtensions = new List<string>();

		foreach (var namedArgument in decoded.NamedArguments)
		{
			if (namedArgument.Name == nameof(AssetAttribute.Discriminator))
			{
				discriminator = namedArgument.Value as string;
			}
			else if (namedArgument.Name == nameof(AssetAttribute.DataExtensions))
			{
				if (namedArgument.Value is
					ImmutableArray<CustomAttributeTypedArgument<string>> extensions)
				{
					foreach (var extension in extensions)
					{
						dataExtensions.Add(extension.Value as string ?? "");
					}
				}
			}
		}

		return new AssetAttributeData(discriminator, dataExtensions);
	}


	private static string? GetAttributeTypeName(
		MetadataReader reader,
		CustomAttribute attribute
	)
	{
		var typeHandle = attribute.Constructor.Kind switch
		{
			HandleKind.MemberReference => reader
				.GetMemberReference((MemberReferenceHandle)attribute.Constructor)
				.Parent,
			HandleKind.MethodDefinition => reader
				.GetMethodDefinition((MethodDefinitionHandle)attribute.Constructor)
				.GetDeclaringType(),
			_ => default(EntityHandle),
		};

		return typeHandle.IsNil ? null : GetTypeName(reader, typeHandle);
	}


	private static string? GetTypeName(MetadataReader reader, EntityHandle typeHandle)
	{
		switch (typeHandle.Kind)
		{
			case HandleKind.TypeReference:
				{
					var reference = reader.GetTypeReference((TypeReferenceHandle)typeHandle);

					if (reference.ResolutionScope.Kind == HandleKind.TypeReference)
					{
						var parent = GetTypeName(reader, reference.ResolutionScope);
						return $"{parent}+{reader.GetString(reference.Name)}";
					}

					var ns = reader.GetString(reference.Namespace);
					var name = reader.GetString(reference.Name);

					return string.IsNullOrEmpty(ns) ? name : $"{ns}.{name}";
				}
			case HandleKind.TypeDefinition:
				return GetTypeDefinitionFullName(
					reader,
					(TypeDefinitionHandle)typeHandle
				);
			default:
				return null;
		}
	}


	private static string GetTypeDefinitionFullName(
		MetadataReader reader,
		TypeDefinitionHandle handle
	)
	{
		var type = reader.GetTypeDefinition(handle);
		var name = reader.GetString(type.Name);
		var declaringType = type.GetDeclaringType();

		if (!declaringType.IsNil)
		{
			return $"{GetTypeDefinitionFullName(reader, declaringType)}+{name}";
		}

		var ns = reader.GetString(type.Namespace);
		return string.IsNullOrEmpty(ns) ? name : $"{ns}.{name}";
	}


	private sealed record AssetAttributeData(
		string? Discriminator,
		IReadOnlyList<string> DataExtensions
	);


	private sealed class AttributeTypeProvider : ICustomAttributeTypeProvider<string>
	{
		public string GetPrimitiveType(PrimitiveTypeCode typeCode) =>
			typeCode.ToString();


		public string GetSystemType() => "System.Type";


		public string GetSZArrayType(string elementType) => $"{elementType}[]";


		public string GetTypeFromDefinition(
			MetadataReader reader,
			TypeDefinitionHandle handle,
			byte rawTypeKind
		) =>
			GetTypeDefinitionFullName(reader, handle);


		public string GetTypeFromReference(
			MetadataReader reader,
			TypeReferenceHandle handle,
			byte rawTypeKind
		) =>
			GetTypeName(reader, handle) ?? "";


		public string GetTypeFromSerializedName(string name) => name;


		public PrimitiveTypeCode GetUnderlyingEnumType(string type) =>
			PrimitiveTypeCode.Int32;


		public bool IsSystemType(string type) => type == "System.Type";
	}
}



internal sealed record AssetDataExtensionDeclaration(
	string Extension,
	string? Discriminator,
	string Owner
);



public static class AssetDataExtensionList
{
	public static void WriteToFile(
		string path,
		IEnumerable<AssetDataExtensionEntry> entries
	)
	{
		var directory = Path.GetDirectoryName(Path.GetFullPath(path));
		if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

		File.WriteAllLines(
			path,
			entries.Select(x => $"{x.Extension}|{x.Discriminator}")
		);
	}


	public static IReadOnlyList<AssetDataExtensionEntry> ReadFromFile(string path)
	{
		var entries = new List<AssetDataExtensionEntry>();
		var lineNumber = 0;

		foreach (var line in File.ReadLines(path))
		{
			lineNumber++;
			if (string.IsNullOrWhiteSpace(line)) continue;

			var separatorIndex = line.IndexOf('|');

			if (separatorIndex <= 0 || separatorIndex == line.Length - 1)
			{
				throw new InvalidOperationException(
					$"Asset data extension list '{path}' line {lineNumber} is invalid; " +
					"expected extension|discriminator."
				);
			}

			entries.Add(
				new AssetDataExtensionEntry(
					line[..separatorIndex],
					line[(separatorIndex + 1)..]
				)
			);
		}

		return entries;
	}
}
