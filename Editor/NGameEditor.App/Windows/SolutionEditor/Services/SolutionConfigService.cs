using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.SolutionEditor.Data;
using NGameEditor.App.Windows.SolutionEditor.Widgets.ConfigureSolutionDialogs;
using Singulink.IO;

namespace NGameEditor.App.Windows.SolutionEditor.Services;



public interface ISolutionConfigService
{
	Task<SolutionConfig?> GetSolutionConfig(Window ownerWindow, SolutionId solutionId);
}



public class SolutionConfigService(
	ISolutionConfigJsonRepository solutionConfigJsonRepository,
	IConfigureSolutionPresenter configureSolutionPresenter
) : ISolutionConfigService
{
	public async Task<SolutionConfig?> GetSolutionConfig(Window ownerWindow, SolutionId solutionId)
	{
		var jsonModel = await solutionConfigJsonRepository.GetSolutionConfig(solutionId);

		var solutionConfig = Validate(solutionId, jsonModel);
		if (solutionConfig != null) return solutionConfig;

		return await configureSolutionPresenter.ConfigureSolution(ownerWindow, solutionId);
	}


	private static SolutionConfig? Validate(
		SolutionId solutionId,
		SolutionConfigJsonModel jsonModel
	)
	{
		var editorProject = jsonModel.EditorProject;
		if (string.IsNullOrWhiteSpace(editorProject)) return null;
		if (!File.Exists(editorProject)) return null;

		var editorProjectPath = FilePath.ParseAbsolute(editorProject);
		return new SolutionConfig(solutionId, editorProjectPath);
	}
}
