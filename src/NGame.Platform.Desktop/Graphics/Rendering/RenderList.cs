namespace NGame.Platform.Desktop.Graphics.Rendering;



internal sealed class RenderList
{
	private const int InitialCapacity = 128;

	private RenderItem[] _items = new RenderItem[InitialCapacity];
	private RenderRun[] _runs = new RenderRun[InitialCapacity];
	private readonly RenderItem[][] _pipelineItems;
	private readonly int[] _pipelineItemCounts;
	private readonly int[] _pipelineWriteIndexes;
	private int _itemCount;
	private int _runCount;
	private int _currentPipelineIndex;

	public ReadOnlySpan<RenderItem> Items => _items.AsSpan(0, _itemCount);
	public ReadOnlySpan<RenderRun> Runs => _runs.AsSpan(0, _runCount);


	public RenderList(int pipelineCount)
	{
		_pipelineItems = new RenderItem[pipelineCount][];
		_pipelineItemCounts = new int[pipelineCount];
		_pipelineWriteIndexes = new int[pipelineCount];

		for (var i = 0; i < pipelineCount; i++)
		{
			_pipelineItems[i] = [];
		}
	}


	public void BeginFrame()
	{
		_itemCount = 0;
		_runCount = 0;
	}


	public void BeginPipeline(int pipelineIndex) =>
		_currentPipelineIndex = pipelineIndex;


	public void Add(int layer, float depth, uint batchKey, int payloadIndex)
	{
		EnsureItemCapacity(_itemCount + 1);

		_items[_itemCount] = new RenderItem(
			layer,
			depth,
			_currentPipelineIndex,
			batchKey,
			payloadIndex,
			_itemCount
		);
		_itemCount++;
	}


	public void SortAndGroup()
	{
		var items = _items.AsSpan(0, _itemCount);
		items.Sort();

		Array.Clear(_pipelineItemCounts);
		Array.Clear(_pipelineWriteIndexes);

		foreach (ref readonly var item in items)
		{
			_pipelineItemCounts[item.PipelineIndex]++;
		}

		for (var pipelineIndex = 0; pipelineIndex < _pipelineItems.Length; pipelineIndex++)
		{
			EnsurePipelineItemCapacity(pipelineIndex, _pipelineItemCounts[pipelineIndex]);
		}

		foreach (ref readonly var item in items)
		{
			var pipelineIndex = item.PipelineIndex;
			var writeIndex = _pipelineWriteIndexes[pipelineIndex]++;
			_pipelineItems[pipelineIndex][writeIndex] = item;
		}

		BuildRuns();
	}


	public ReadOnlySpan<RenderItem> GetPipelineItems(int pipelineIndex) =>
		_pipelineItems[pipelineIndex].AsSpan(0, _pipelineItemCounts[pipelineIndex]);


	private void BuildRuns()
	{
		_runCount = 0;

		var runStart = 0;
		while (runStart < _itemCount)
		{
			var pipelineIndex = _items[runStart].PipelineIndex;
			var runEnd = runStart + 1;

			while (
				runEnd < _itemCount &&
				_items[runEnd].PipelineIndex == pipelineIndex
			)
			{
				runEnd++;
			}

			EnsureRunCapacity(_runCount + 1);
			_runs[_runCount] = new RenderRun(
				pipelineIndex,
				runStart,
				runEnd - runStart
			);
			_runCount++;
			runStart = runEnd;
		}
	}


	private void EnsureItemCapacity(int capacity)
	{
		if (_items.Length >= capacity) return;

		var newCapacity = Math.Max(capacity, _items.Length * 2);
		Array.Resize(ref _items, newCapacity);
	}


	private void EnsureRunCapacity(int capacity)
	{
		if (_runs.Length >= capacity) return;

		var newCapacity = Math.Max(capacity, _runs.Length * 2);
		Array.Resize(ref _runs, newCapacity);
	}


	private void EnsurePipelineItemCapacity(int pipelineIndex, int capacity)
	{
		var current = _pipelineItems[pipelineIndex];
		if (current.Length >= capacity) return;

		var newCapacity = Math.Max(capacity, Math.Max(InitialCapacity, current.Length * 2));
		Array.Resize(ref current, newCapacity);
		_pipelineItems[pipelineIndex] = current;
	}
}
