using System.Reflection;
using NGame.Engine;

namespace NGame.Editor.Core.Projects;



/// <summary>
/// Finds the asset and component types of an assembly the same way the engine's
/// own registration does, so the editor offers exactly the types a game can use.
/// </summary>
internal static class ProjectTypeScanner
{
	public static ProjectTypes Scan(IEnumerable<Assembly> assemblies)
	{
		var types = assemblies
			.SelectMany(GetLoadableTypes)
			.Distinct()
			.ToList();

		var assetTypes = types
			.Where(IsAssetType)
			.Select(type => new AssetTypeInfo(
				AssetAttribute.GetName(type),
				AssetAttribute.GetDiscriminator(type),
				type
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

		return new ProjectTypes(assetTypes, componentTypes);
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
