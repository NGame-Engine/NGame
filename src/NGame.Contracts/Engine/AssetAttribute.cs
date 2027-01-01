using System.Reflection;

namespace NGame.Engine;



[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class AssetAttribute : Attribute
{
	public string? Name { get; set; }

	/// <summary>
	/// The key used to identify this asset type in a scene asset file.
	/// <para>
	/// If this is not set, the fully qualified filename will be used.
	/// That works fine, but if the namespace or class name is changed,
	/// the asset type will not be recognized in a previously saved scene.
	/// </para> 
	/// </summary>
	public string? Discriminator { get; set; }

	/// <summary>
	/// File extensions this asset type stores as data files, such as
	/// <c>.png</c> for a texture. Each extension is normalized to lowercase
	/// with a leading dot.
	/// </summary>
	public string[]? DataExtensions { get; set; }


	public static string GetName(Type type) =>
		GetFrom(type)?.Name ?? type.Name;


	public static string GetDiscriminator(Type type) =>
		GetFrom(type)?.Discriminator ?? type.FullName!;


	public static IReadOnlyList<string> GetDataExtensions(Type type) =>
		GetFrom(type)?.DataExtensions?.Select(AssetDataExtensions.Normalize).ToList() ??
		[];


	internal static AssetAttribute? GetFrom(Type type) =>
		type.GetCustomAttribute<AssetAttribute>();
}
