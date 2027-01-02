namespace NGame.Rendering.SilkNet;



public sealed class SilkNetRendererOptions
{
	public required Func<string, nint> GetProcAddress { get; init; }
	public GlDialect? Dialect { get; init; }
}
