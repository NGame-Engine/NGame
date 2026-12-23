using System.Numerics;
using FontStashSharp.Interfaces;

namespace NGame.Platform.Desktop.Graphics.Texts;



internal interface IFontRenderer : IFontStashRenderer2
{
	void Begin(Matrix4x4 projection);
	void End();
}
