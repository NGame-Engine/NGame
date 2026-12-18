using System.IO;
using System.Text.Json;
using NGameEditor.App.Shared;
using NGameEditor.App.Windows.Launcher.Data;
using Singulink.IO;

namespace NGameEditor.App.Widgets.UserLayouts.Data;



public interface IUserLayoutRepository
{
	UserLayoutJsonModel? GetLayoutForProject(ProjectId projectId);


	void SaveLayoutForProject(
		ProjectId projectId,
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


	public UserLayoutJsonModel? GetLayoutForProject(ProjectId projectId)
	{
		var filePath = GetConfigFilePath(projectId);
		if (!filePath.Exists) return null;

		var allText = File.ReadAllText(filePath.PathExport);

		return JsonSerializer
			.Deserialize<UserLayoutJsonModel>(allText, JsonSerializerOptions);
	}


	public void SaveLayoutForProject(
		ProjectId projectId,
		UserLayoutJsonModel userLayoutJsonModel
	)
	{
		var filePath = GetConfigFilePath(projectId);

		var json = JsonSerializer.Serialize(userLayoutJsonModel, JsonSerializerOptions);
		FileHelper.SaveFileContentViaIntermediate(json, filePath);
	}


	private IAbsoluteFilePath GetConfigFilePath(ProjectId projectId) =>
		specialDirectoryProvider
			.GetProjectSubfolder(projectId)
			.CombineFile("user-layout.json");
}
