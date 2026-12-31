using System.Collections;
using System.Text.Json;
using NGame.Editor.Core.Assets;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Palettes;



internal sealed class PaletteIndex : IPaletteIndex
{
	private readonly IAssetFileIndex _assets;
	private readonly ProjectTypes _types;
	private readonly JsonSerializerOptions _jsonOptions;
	private readonly object _gate = new();
	private IReadOnlyList<EditorPalette> _palettes = [];


	public IReadOnlyList<EditorPalette> Palettes
	{
		get
		{
			lock (_gate) return _palettes;
		}
	}


	public event Action? Changed;


	public PaletteIndex(
		IAssetFileIndex assets,
		ProjectTypes types,
		JsonSerializerOptions jsonOptions
	)
	{
		_assets = assets;
		_types = types;
		_jsonOptions = jsonOptions;

		Refresh();
		_assets.Changed += OnAssetsChanged;
	}


	public void Dispose()
	{
		_assets.Changed -= OnAssetsChanged;
	}


	private void OnAssetsChanged()
	{
		Refresh();
		Changed?.Invoke();
	}


	private void Refresh()
	{
		lock (_gate) _palettes = Build();
	}


	private IReadOnlyList<EditorPalette> Build()
	{
		var paletteType = _types.FindAssetType(BuiltInDiscriminators.Palette)?.Type;
		if (paletteType == null) return [];

		var colorsProperty = paletteType.GetProperty("Colors");
		if (colorsProperty == null) return [];

		var palettes = new List<EditorPalette>();

		foreach (var file in _assets
			.GetByDiscriminator(BuiltInDiscriminators.Palette)
			.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase))
		{
			try
			{
				var palette = JsonSerializer.Deserialize(
					File.ReadAllText(file.FilePath),
					paletteType,
					_jsonOptions
				);
				if (palette == null) continue;
				if (colorsProperty.GetValue(palette) is not IEnumerable items) continue;

				var colors = new List<EditorColor>();

				foreach (var item in items)
				{
					if (TryReadColor(item, out var color)) colors.Add(color);
				}

				palettes.Add(new EditorPalette(file.Name, colors));
			}
			catch (Exception e) when (
				e is IOException
					or JsonException
					or NotSupportedException
					or InvalidOperationException
			)
			{
				// Unreadable palettes are skipped; other palettes stay usable.
			}
		}

		return palettes;
	}


	private static bool TryReadColor(object? value, out EditorColor color)
	{
		color = default;
		if (value == null) return false;

		var type = value.GetType();

		if (!TryReadChannel(type, value, "R", out var r) ||
			!TryReadChannel(type, value, "G", out var g) ||
			!TryReadChannel(type, value, "B", out var b) ||
			!TryReadChannel(type, value, "A", out var a))
		{
			return false;
		}

		color = new EditorColor(r, g, b, a);
		return true;
	}


	private static bool TryReadChannel(
		Type type,
		object value,
		string name,
		out byte channel
	)
	{
		var raw =
			type.GetField(name)?.GetValue(value) ??
			type.GetProperty(name)?.GetValue(value);

		if (raw is byte byteValue)
		{
			channel = byteValue;
			return true;
		}

		channel = 0;
		return false;
	}
}
