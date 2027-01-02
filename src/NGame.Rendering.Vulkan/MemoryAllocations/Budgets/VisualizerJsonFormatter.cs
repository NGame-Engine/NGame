using System.Text.Json;
using System.Text.Json.Serialization;
using NGame.Rendering.Vulkan.Base;
using NGame.Rendering.Vulkan.MemoryAllocations.MemoryAllocations;

namespace NGame.Rendering.Vulkan.MemoryAllocations.Budgets;



public enum NodeType
{
	Root = 1,
	Heap = 2,
	DeviceMemory = 3,
	MemorySpot = 4
}



public class VisualizerNodeJsonModel
{
	public int? Id { get; set; }
	public NodeType NodeType { get; set; }
	public string Name { get; set; } = "";
	public IEnumerable<VisualizerNodeJsonModel>? Children { get; set; }
	public ulong Value { get; set; }
	public MemorySpotType? MemorySpotType { get; set; }
	public string? MemoryPropertyFlags { get; set; }
}



[JsonSourceGenerationOptions(
	DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
	PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase
)]
[JsonSerializable(typeof(VisualizerNodeJsonModel))]
internal partial class MemoryBudgetContext : JsonSerializerContext;



public class VisualizerJsonFormatter
{
	public void CreateVisualizationJsonFile(
		ICollection<HeapBudgetSnapshot> heapBudgetSnapshots
	)
	{
		var rootJsonModel = CreateJsonModel(heapBudgetSnapshots);
		using var fileStream =
			new FileStream("vulkan-memory-snapshot.json", FileMode.Create);

		JsonSerializer.Serialize(
			fileStream,
			rootJsonModel,
			MemoryBudgetContext.Default.VisualizerNodeJsonModel
		);
	}


	private static VisualizerNodeJsonModel CreateJsonModel(
		ICollection<HeapBudgetSnapshot> heapBudgetSnapshots
	) =>
		new()
		{
			Name = "Total",
			NodeType = NodeType.Root,
			Children =
				heapBudgetSnapshots
					.Select(CreateHeapJsonModel)
		};


	private static VisualizerNodeJsonModel CreateHeapJsonModel(
		HeapBudgetSnapshot heapBudgetSnapshot
	)
	{
		var freeSpace =
			heapBudgetSnapshot.VkMemoryHeap.MemoryHeap.Size -
			heapBudgetSnapshot
				.DeviceMemorySnapshots
				.Sum(x => x.Size);

		return new VisualizerNodeJsonModel
		{
			Id = heapBudgetSnapshot.VkMemoryHeap.Index,
			NodeType = NodeType.Heap,
			Children = heapBudgetSnapshot
				.DeviceMemorySnapshots
				.Select(CreateDeviceMemoryJsonModel)
				.Append(
					new VisualizerNodeJsonModel
					{
						Name = "Free",
						Value = freeSpace.InByte
					}
				)
		};
	}


	private static VisualizerNodeJsonModel CreateDeviceMemoryJsonModel(
		DeviceMemorySnapshot deviceMemorySnapshot
	)
	{
		var freeSpace =
			deviceMemorySnapshot.Size -
			deviceMemorySnapshot
				.SpotSnapshots
				.Sum(x => x.AllocationSize);


		return new VisualizerNodeJsonModel
		{
			Id = deviceMemorySnapshot.VkMemoryType.Index,
			NodeType = NodeType.DeviceMemory,
			MemoryPropertyFlags = deviceMemorySnapshot.VkMemoryType.MemoryType
				.PropertyFlags.ToString(),
			Children = deviceMemorySnapshot
				.SpotSnapshots
				.Select(CreateSpotJsonModel)
				.Append(
					new VisualizerNodeJsonModel
					{
						NodeType = NodeType.MemorySpot,
						Name = "Free",
						Value = freeSpace.InByte,
						MemorySpotType = MemorySpotType.Free
					}
				)
		};
	}


	private static VisualizerNodeJsonModel CreateSpotJsonModel(
		DeviceMemorySpotSnapshot spotSnapshot
	) =>
		new()
		{
			NodeType = NodeType.MemorySpot,
			Name = spotSnapshot.Name,
			Value = spotSnapshot.AllocationSize.InByte,
			MemorySpotType = spotSnapshot.MemorySpotType
		};
}

