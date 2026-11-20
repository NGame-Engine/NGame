using System.Drawing;

namespace NGame.Platform.Desktop.Graphics.Apis;



public record TextureKey(uint Handle, uint Width, uint Height)
{
	public Size Size => new((int)Width, (int)Height);
}
