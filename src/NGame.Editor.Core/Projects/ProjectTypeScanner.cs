using System.Reflection;
using NGame.Engine;

namespace NGame.Editor.Core.Projects;



internal static class ProjectTypeScanner
{
	public static ProjectTypes Scan(IEnumerable<Assembly> assemblies)
	{
		var distinctAssemblies = assemblies.Distinct().ToList();
		var types = distinctAssemblies
			.SelectMany(GetLoadableTypes)
			.Distinct()
			.ToList();

		var assetTypes = types
			.Where(IsAssetType)
			.Select(type => new AssetTypeInfo(
				AssetAttribute.GetName(type),
				AssetAttribute.GetDiscriminator(type),
				type,
				AssetAttribute.GetDataExtensions(type)
			))
			.OrderBy(x => x.Name, StringComparer.Ordinal)
			.ToList();

		var componentTypes = types
			.Where(IsComponentType)
			.Select(type => new ComponentTypeInfo(
				ComponentAttribute.GetName(type),
				ComponentAttribute.GetDiscriminator(type),
				type
			))
			.OrderBy(x => x.Name, StringComparer.Ordinal)
			.ToList();

		var assetDiscriminatorsByExtension = BuildAssetDataExtensionMap(
			CollectAssetDataExtensionDeclarations(distinctAssemblies, assetTypes)
		);

		return new ProjectTypes(
			assetTypes,
			componentTypes,
			assetDiscriminatorsByExtension
		);
	}


	internal static IReadOnlyDictionary<string, string> BuildAssetDataExtensionMap(
		IEnumerable<(string Extension, string Discriminator, string Owner)> declarations
	)
	{
		var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		var owners = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		foreach (var (extension, discriminator, owner) in declarations)
		{
			if (!AssetDataExtensions.TryNormalize(extension, out var normalized))
			{
				throw new InvalidOperationException(
					$"{owner} declares invalid asset data file extension '{extension}'"
				);
			}

			if (string.IsNullOrWhiteSpace(discriminator))
			{
				throw new InvalidOperationException(
					$"{owner} declares asset data file extension '{normalized}' " +
					"without a discriminator"
				);
			}

			if (result.ContainsKey(normalized))
			{
				throw new InvalidOperationException(
					$"Asset data file extension '{normalized}' is declared by both " +
					$"{owners[normalized]} and {owner}"
				);
			}

			result[normalized] = discriminator;
			owners[normalized] = owner;
		}

		return result;
	}


	private static IEnumerable<(string Extension, string Discriminator, string Owner)>
		CollectAssetDataExtensionDeclarations(
			IEnumerable<Assembly> assemblies,
			IEnumerable<AssetTypeInfo> assetTypes
		)
	{
		foreach (var assetType in assetTypes)
		{
			foreach (var extension in assetType.DataExtensions)
			{
				yield return (
					extension,
					assetType.Discriminator,
					$"asset type '{assetType.Type.FullName}'"
				);
			}
		}

		foreach (var assembly in assemblies.OrderBy(
			x => x.FullName,
			StringComparer.Ordinal
		))
		{
			foreach (var attribute in assembly.GetCustomAttributes<AssetDataExtensionAttribute>())
			{
				yield return (
					attribute.Extension,
					attribute.Discriminator,
					$"assembly '{assembly.GetName().Name}'"
				);
			}
		}
	}


	internal static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
	{
		try
		{
			return assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException e)
		{
			return e.Types.Where(x => x != null)!;
		}
	}


	private static bool IsAssetType(Type type) =>
		!type.IsAbstract &&
		typeof(Asset).IsAssignableFrom(type);


	private static bool IsComponentType(Type type) =>
		!type.IsAbstract &&
		(typeof(INGameScript).IsAssignableFrom(type) ||
			type.GetCustomAttribute<ComponentAttribute>() != null);
}
