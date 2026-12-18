using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NGame.Aot;

namespace NGame.Engine;



/// <summary>
/// Creates the component array factory that a component type needs to be
/// storable in a chunk.
/// </summary>
internal static class ComponentArrayFactory
{
	private static readonly MethodInfo GenericForMethod =
		typeof(ComponentArrayFactory)
			.GetMethod(
				nameof(For),
				BindingFlags.NonPublic | BindingFlags.Static,
				Type.EmptyTypes
			)!;


	/// <summary>
	/// Creates the array factory of <paramref name="componentType"/> through
	/// reflection. Not compatible with native AOT; the generated registration
	/// emits the factory instead.
	/// </summary>
	[RequiresDynamicCode(Messages.Trimming)]
	[UnconditionalSuppressMessage(
		"Trimming",
		"IL2060",
		Justification =
			"The generic method only creates an array of its type argument, so there are no members to preserve."
	)]
	public static Func<int, Array> For(Type componentType) =>
		(Func<int, Array>)GenericForMethod
			.MakeGenericMethod(componentType)
			.Invoke(null, null)!;


	internal static Func<int, Array> For<TComponent>() => size => new TComponent[size];
}
