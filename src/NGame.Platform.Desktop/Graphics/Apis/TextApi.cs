using System.Numerics;
using FontStashSharp;
using NGame.Engine;
using NGame.Platform.Desktop.Graphics.Texts;

namespace NGame.Platform.Desktop.Graphics.Apis;



public class TextApi(IFontRenderer fontStashRenderer)
{
	private readonly Dictionary<Guid, FontEntry> _fontEntries = [];


	public void Add(Entity entity, byte[]? fontBytes, int size)
	{
		var fontEntry = GetFontEntry(fontBytes, size);
		_fontEntries.Add(entity.Id, fontEntry);
	}


	private static FontEntry GetFontEntry(byte[]? fontBytes, int size)
	{
		var fontSystem = new FontSystem();
		if (fontBytes == null) return new FontEntry(fontSystem, null);

		fontSystem.AddFont(fontBytes);
		var spriteFontBase = fontSystem.GetFont(size);
		return new FontEntry(fontSystem, spriteFontBase);
	}


	public void Remove(Entity entity)
	{
		var fontEntry = _fontEntries[entity.Id];
		fontEntry.FontSystem.Dispose();
		_fontEntries.Remove(entity.Id);
	}


	public void DrawTexts()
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
				"Hello from TextApi!",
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
