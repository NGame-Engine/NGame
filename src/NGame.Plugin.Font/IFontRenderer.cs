using FontStashSharp.Interfaces;

namespace NGame.Plugin.Font;



internal interface IFontRenderer : IFontStashRenderer2
{
	void Begin();
	void End();
}
