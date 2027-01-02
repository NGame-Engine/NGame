namespace NGame.Rendering.Vulkan.MemoryAllocations;



public static class MathHelper
{
	public static ulong AlignUp(ulong value, ulong alignment)
	{
		if (ulong.IsPow2(alignment) == false)
		{
			throw new ArgumentException("Alignment must be a power of 2");
		}

		return (value + alignment - 1) & ~(alignment - 1);
	}
}

