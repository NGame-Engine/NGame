namespace NGame.Platform.Desktop.Graphics.Rendering;



internal readonly struct RenderItem(
	int layer,
	float depth,
	int pipelineIndex,
	uint batchKey,
	int payloadIndex,
	int sequence
) : IComparable<RenderItem>
{
	public int Layer { get; } = layer;
	public float Depth { get; } = depth;
	public int PipelineIndex { get; } = pipelineIndex;
	public uint BatchKey { get; } = batchKey;
	public int PayloadIndex { get; } = payloadIndex;
	public int Sequence { get; } = sequence;


	public int CompareTo(RenderItem other)
	{
		var layerComparison = Layer.CompareTo(other.Layer);
		if (layerComparison != 0) return layerComparison;

		var depthComparison = other.Depth.CompareTo(Depth);
		if (depthComparison != 0) return depthComparison;

		var pipelineComparison = PipelineIndex.CompareTo(other.PipelineIndex);
		if (pipelineComparison != 0) return pipelineComparison;

		var batchComparison = BatchKey.CompareTo(other.BatchKey);
		if (batchComparison != 0) return batchComparison;

		return Sequence.CompareTo(other.Sequence);
	}
}
