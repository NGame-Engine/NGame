using System;
using System.Threading.Tasks;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Widgets.UserLayouts.Services;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.Launcher.Services;
using NGameEditor.App.Windows.SolutionEditor.Data;
using NGameEditor.App.Windows.SolutionEditor.Services;
using ReactiveUI;

namespace NGameEditor.App.Windows.SolutionEditor.Widgets.SolutionEditorWindows;



public interface ISolutionEditorWindow
{
	event Action<SolutionConfig> Opened;
	event Action Closing;

	bool IsActive { get; }
	SolutionConfig? SolutionConfig { get; }
	SolutionEditorViewModel? ViewModel { get; }

	Task Open(SolutionId solutionId);
	void SetSceneName(string name);
	void Close();
}



public class SolutionEditorWindowContainer(
	Func<SolutionEditorViewModel> viewModelFactory,
	ISceneSaver sceneSaver,
	IProjectUsageRepository projectUsageRepository,
	ISolutionConfigService solutionConfigService,
	IUserLayoutProvider userLayoutProvider
) : ISolutionEditorWindow
{
	public event Action<SolutionConfig>? Opened;
	public event Action? Closing;


	public bool IsActive => SolutionEditorWindow?.IsActive == true;
	public SolutionConfig? SolutionConfig { get; private set; }
	public SolutionEditorViewModel? ViewModel { get; private set; }

	private SolutionEditorWindow? SolutionEditorWindow { get; set; }
	private string ProjectName { get; set; } = "";
	private string SceneFileName { get; set; } = "";


	public async Task Open(SolutionId solutionId)
	{
		if (SolutionEditorWindow != null) throw new InvalidOperationException();

		projectUsageRepository.MarkProjectAsOpened(solutionId);


		ViewModel = viewModelFactory();
		ViewModel.SaveScene = ReactiveCommand.Create(sceneSaver.SaveCurrentScene);
		ViewModel.UserLayout = userLayoutProvider.GetUserLayout(solutionId);
		SolutionEditorWindow = new SolutionEditorWindow { DataContext = ViewModel };

		SolutionEditorWindow.Closing += (_, _) => Close();
		SolutionEditorWindow.Show();

		ProjectName = solutionId.SolutionFilePath.NameWithoutExtension;
		UpdateTitle();

		SolutionConfig = await solutionConfigService.GetSolutionConfig(SolutionEditorWindow, solutionId);
		if (SolutionConfig == null) return;
		Opened?.Invoke(SolutionConfig);
	}


	public void SetSceneName(string name)
	{
		SceneFileName = name;
		UpdateTitle();
	}


	public void Close()
	{
		if (SolutionEditorWindow == null) return;

		var projectWindow = SolutionEditorWindow;
		SolutionEditorWindow = null;

		Closing?.Invoke();
		projectWindow.Close();
	}


	private void UpdateTitle()
	{
		if (SolutionEditorWindow == null) return;
		SolutionEditorWindow.Title = $"{ProjectName} - {SceneFileName}";
	}
}
