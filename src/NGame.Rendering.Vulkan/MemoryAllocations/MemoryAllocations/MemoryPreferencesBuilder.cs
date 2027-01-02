using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;



public class MemoryPreferencesBuilder(
	MemoryPropertyFlags requiredFlags,
	MemoryPropertyFlags preferOnFlags,
	MemoryPropertyFlags preferOffFlags
)
{
	private MemoryPropertyFlags RequiredFlags { get; set; } = requiredFlags;
	private MemoryPropertyFlags PreferOnFlags { get; set; } = preferOnFlags;
	private MemoryPropertyFlags PreferOffFlags { get; set; } = preferOffFlags;


	public MemoryPreferencesBuilder RequireFlags(MemoryPropertyFlags flags)
	{
		RequiredFlags |= flags;
		return this;
	}


	public MemoryPreferencesBuilder PreferFlagsOn(MemoryPropertyFlags flags)
	{
		PreferOnFlags |= flags;
		return this;
	}


	public MemoryPreferencesBuilder PreferFlagsOff(MemoryPropertyFlags flags)
	{
		PreferOffFlags |= flags;
		return this;
	}


	public MemoryPreferences Build() =>
		new(
			RequiredFlags,
			PreferOnFlags,
			PreferOffFlags
		);
}

