namespace NGame.Rendering.SilkNet.Apis;



internal readonly record struct TextureKey(
	uint Handle,
	uint Width,
	uint Height,
	int Generation
);
