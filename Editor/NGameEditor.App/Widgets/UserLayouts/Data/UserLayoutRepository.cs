using System.IO;
using System.Text.Json;
using NGameEditor.App.Shared;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.Bridge.Shared;
using Singulink.IO;

namespace NGameEditor.App.Widgets.UserLayouts.Data;



public interface IUserLayoutRepository
{
	UserLayoutJsonModel? GetLayoutForProject(SolutionId solutionId);


	void SaveLayoutForProject(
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


	public UserLayoutJsonModel? GetLayoutForProject(SolutionId solutionId)
	{
		var filePath = GetConfigFilePath(solutionId);
		if (!filePath.Exists) return null;

		var allText = File.ReadAllText(filePath.PathExport);

		return JsonSerializer
			.Deserialize<UserLayoutJsonModel>(allText, JsonSerializerOptions);
	}


	public void SaveLayoutForProject(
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
