using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Base;



public static class ChainableExtensions
{
	public static unsafe TBaseInStructure? SearchInPNextChain<TBaseInStructure>(
		this IChainable chainable,
		StructureType structureType
	) where TBaseInStructure : unmanaged
	{
		for (var s = chainable.PNext; s != null; s = s->PNext)
		{
			if (s->SType == structureType)
			{
				return *(TBaseInStructure*)s;
			}
		}

		return null;
	}
}

