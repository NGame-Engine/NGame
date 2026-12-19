using System.IO;
using System.Text.Json;
using NGame.Editor.App.Shared;
using NGame.Editor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGame.Editor.App.Widgets.UserLayouts.Data;



public interface IUserLayoutRepository
{
	UserLayoutJsonModel? GetLayoutForSolution(SolutionId solutionId);


	void SaveLayoutForSolution(
		SolutionId solutionId,
		UserLayoutJsonModel userLayoutJsonModel
	);
}



public class UserLayoutRepository(
	ISpecialDirectoryProvider specialDirectoryProvider
) : IUserLayoutRepository
{
	private static readonly JsonSerializerOptions JsonSerializerOptions =
		new()
		{
			WriteIndented = true,
			Converters = { new WidgetIdConverter() }
		};


	public UserLayoutJsonModel? GetLayoutForSolution(SolutionId solutionId)
	{
		var filePath = GetConfigFilePath(solutionId);
		if (!filePath.Exists) return null;

		var allText = File.ReadAllText(filePath.PathExport);

		return JsonSerializer
			.Deserialize<UserLayoutJsonModel>(allText, JsonSerializerOptions);
	}


	public void SaveLayoutForSolution(
		SolutionId solutionId,
		UserLayoutJsonModel userLayoutJsonModel
	)
	{
		var filePath = GetConfigFilePath(solutionId);

		var json = JsonSerializer.Serialize(userLayoutJsonModel, JsonSerializerOptions);
		FileHelper.SaveFileContentViaIntermediate(json, filePath);
	}


	private IAbsoluteFilePath GetConfigFilePath(SolutionId solutionId) =>
		specialDirectoryProvider
			.GetSolutionSubfolder(solutionId)
			.CombineFile("user-layout.json");
}
