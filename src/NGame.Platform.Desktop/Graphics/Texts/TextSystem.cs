using System.Numerics;
using FontStashSharp;
using NGame.Assets;
using NGame.Engine;

namespace NGame.Platform.Desktop.Graphics.Texts;



public class TextSystem(
	IAssetProvider assetProvider,
	IFontRenderer fontStashRenderer
)
	: ISystem<FontRenderer>
{
	private readonly Dictionary<Entity, FontEntry> _fontEntries = [];


	public void Add(Entity entity, FontRenderer component)
	{
		var fontEntry = GetFontEntry(component);
		_fontEntries.Add(entity, fontEntry);
	}


	private FontEntry GetFontEntry(FontRenderer fontRenderer)
	{
		var fontSystem = new FontSystem();

		if (fontRenderer.Font == null) return new FontEntry(fontSystem, null);

		var assetId = fontRenderer.Font.Id;
		var fontBytes = assetProvider.GetData(assetId);
		fontSystem.AddFont(fontBytes);
		var spriteFontBase = fontSystem.GetFont(fontRenderer.Size);
		return new FontEntry(fontSystem, spriteFontBase);
	}


	public void Remove(Entity entity, FontRenderer component)
	{
		var fontEntry = _fontEntries[entity];
		fontEntry.FontSystem.Dispose();
		_fontEntries.Remove(entity);
	}


	public void Update()
	{
		var fontEntries =
			_fontEntries
				.Values
				.Where(x => x.SpriteFontBase != null);

		fontStashRenderer.Begin(
			Matrix4x4.CreateOrthographicOffCenter(
				0,
				400,
				300,
				0,
				-1,
				1
			)
		);

		foreach (var fontEntry in fontEntries)
		{
			fontEntry.SpriteFontBase!.DrawText(
				fontStashRenderer,
				"Hello!",
				new Vector2(0, 0),
				FSColor.Crimson
			);
		}

		fontStashRenderer.End();
	}


	public void Destroy()
	{
		foreach (var fontEntry in _fontEntries.Values)
		{
			fontEntry.FontSystem.Dispose();
		}
	}



	private class FontEntry(FontSystem fontSystem, SpriteFontBase? spriteFontBase)
	{
		public FontSystem FontSystem { get; } = fontSystem;
		public SpriteFontBase? SpriteFontBase { get; } = spriteFontBase;
	}
}
