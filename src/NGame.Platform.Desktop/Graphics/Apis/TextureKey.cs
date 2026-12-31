using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Apis;



internal record TextureKey(uint Handle, uint Width, uint Height)
{
	public IntVector2 Size => new((int)Width, (int)Height);
}
