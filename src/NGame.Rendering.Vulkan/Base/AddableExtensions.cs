using System.Numerics;

namespace NGame.Rendering.Vulkan.Base;



public static class AddableExtensions
{
	public static TAddable Sum<TItem, TAddable>(
		this IEnumerable<TItem> source,
		Func<TItem, TAddable> getAddable
	) where TAddable : unmanaged, IAdditionOperators<TAddable, TAddable, TAddable>
	{
		var sum = default(TAddable);
		foreach (var item in source)
		{
			sum = checked(sum + getAddable(item));
		}

		return sum;
	}
}

