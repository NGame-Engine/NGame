using System.Reflection;


namespace NGame.Engine;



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
		type.GetCustomAttribute<ComponentAttribute>();
}
