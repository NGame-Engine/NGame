using NGame.Editor;

namespace NGame.Editor.Core.Palettes;



public sealed record EditorPalette(string Name, IReadOnlyList<EditorColor> Colors);



public interface IPaletteIndex : IDisposable
{
	IReadOnlyList<EditorPalette> Palettes { get; }

	event Action? Changed;
}
