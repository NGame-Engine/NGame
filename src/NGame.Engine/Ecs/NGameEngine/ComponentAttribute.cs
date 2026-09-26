#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public sealed class ComponentAttribute : Attribute
{
	public string? Name { get; set; }
	public string? Discriminator { get; set; }


	public static string GetName(Type type) =>
		GetAttribute(type)?.Name ?? type.Name;


	public static string GetDiscriminator(Type type) =>
		GetAttribute(type)?.Discriminator ?? type.FullName!;


	private static ComponentAttribute? GetAttribute(Type type) =>
		type
			.GetCustomAttributes(false)
			.OfType<ComponentAttribute>()
			.FirstOrDefault();
}
