using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace NGame.Ecs.Worlds;



/// <summary>
/// Knows how to create the component array of a component type. Chunks store
/// components in arrays typed by their component type, and creating such an
/// array from a <see cref="Type"/> alone requires dynamic code, so the types
/// that can be stored are registered up front.
/// </summary>
internal class ComponentTypeRegistry
{
	private readonly Dictionary<Type, Func<int, Array>> _createArrays = [];


	public void Add(Type componentType, Func<int, Array> createArray) =>
		_createArrays[componentType] = createArray;


	public Array CreateArray(Type componentType, int size)
	{
		if (_createArrays.TryGetValue(componentType, out var createArray))
		{
			return createArray(size);
		}

		if (!RuntimeFeature.IsDynamicCodeSupported)
		{
			throw new InvalidOperationException(
				$"No component array factory is registered for type " +
				$"'{componentType.FullName}', and it cannot be created reflectively " +
				$"because dynamic code is not supported. Declare the type in a " +
				$"JsonSerializerContext and call the generated " +
				$"UseAOTNGameTypesInThisAssembly."
			);
		}

		return CreateReflectively(componentType, size);
	}


	[UnconditionalSuppressMessage(
		"AOT",
		"IL3050",
		Justification =
			"Reflection is used only when the runtime reports that dynamic code is supported, which is false under native AOT."
	)]
	private static Array CreateReflectively(Type componentType, int size) =>
		Array.CreateInstance(componentType, size);
}
