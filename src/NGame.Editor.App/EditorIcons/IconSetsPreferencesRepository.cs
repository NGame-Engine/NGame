using System.Text.Json;
using NGame.Editor.App.Shared;
using Singulink.IO;

namespace NGame.Editor.App.EditorIcons;



public interface IIconSetsPreferencesRepository
{
	IReadOnlyList<string> Load();
	void Save(IReadOnlyList<string> order);
}



public sealed class IconSetsJsonModel
{
	public List<string> Order { get; set; } = [];
}



public sealed class IconSetsPreferencesRepository(
	ISpecialDirectoryProvider specialDirectoryProvider
) : IIconSetsPreferencesRepository
{
	private static readonly JsonSerializerOptions JsonSerializerOptions = new()
	{
		WriteIndented = true,
	};


	public IReadOnlyList<string> Load()
	{
		var filePath = GetFilePath();
		if (!filePath.Exists) return [];

		try
		{
			var allText = File.ReadAllText(filePath.PathExport);
			var model = JsonSerializer.Deserialize<IconSetsJsonModel>(
				allText,
				JsonSerializerOptions
			);

			return model?.Order ?? [];
		}
		catch (JsonException)
		{
			return [];
		}
	}


	public void Save(IReadOnlyList<string> order)
	{
		var filePath = GetFilePath();
		var model = new IconSetsJsonModel { Order = [.. order] };

		var json = JsonSerializer.Serialize(model, JsonSerializerOptions);
		FileHelper.SaveFileContentViaIntermediate(json, filePath);
	}


	private IAbsoluteFilePath GetFilePath() =>
		specialDirectoryProvider
			.GetUserDirectory()
			.CombineFile("icon-sets.json");
}
