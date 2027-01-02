using System.Text;
using NGame.Rendering.Vulkan.Base;

namespace NGame.Rendering.Vulkan.MemoryAllocations.Budgets;



public class SimpleMemoryBudgetFormatter
{
	public string Format(IEnumerable<HeapBudgetSnapshot> heapBudgetSnapshots)
	{
		var stringBuilder = new StringBuilder();

		foreach (var heapBudget in heapBudgetSnapshots)
		{
			stringBuilder.AppendLine($"Heap {heapBudget.VkMemoryHeap.Index}");

			void AppendIndented(int indent, string name, object value)
			{
				var key = "";
				for (int i = 0; i < indent; i++)
				{
					key += "  ";
				}

				key += name;
				stringBuilder.AppendLine($"{key,-20}{value,15}");
			}


			AppendIndented(1, "DeviceMemories", "");

			AppendIndented(
				2,
				"Amount",
				heapBudget.DeviceMemorySnapshots.Count
			);

			AppendIndented(
				2,
				"Total Size",
				heapBudget.DeviceMemorySnapshots.Sum(x => x.Size)
			);


			AppendIndented(1, "ReservedSpots", "");

			AppendIndented(
				2,
				"Amount",
				heapBudget
					.DeviceMemorySnapshots
					.SelectMany(x => x.SpotSnapshots)
					.Count()
			);

			AppendIndented(
				2,
				"Total Size",
				heapBudget
					.DeviceMemorySnapshots
					.SelectMany(x => x.SpotSnapshots)
					.Sum(x => x.AllocationSize)
			);


			AppendIndented(
				1,
				"Budget",
				heapBudget.HeapBudgetProperties?.Budget ?? ByteSize.Zero
			);


			AppendIndented(
				1,
				"Usage",
				heapBudget.HeapBudgetProperties?.Usage ?? ByteSize.Zero
			);
		}


		return stringBuilder.ToString();
	}
}

