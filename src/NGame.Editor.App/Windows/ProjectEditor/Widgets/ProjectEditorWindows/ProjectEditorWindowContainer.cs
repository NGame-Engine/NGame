using System.Reactive.Linq;
using Avalonia.Controls;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.UserLayouts.Services;
using NGame.Editor.App.Windows.Launcher.Data;
using NGame.Editor.App.Windows.Launcher.Services;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;



public interface IProjectEditorWindow
{
	event Action<SolutionId> Opened;
	event Action Closing;

	bool IsActive { get; }
	SolutionId? SolutionId { get; }
	ProjectEditorViewModel? ViewModel { get; }
	Window? Window { get; }

	void Open(SolutionId solutionId);
	void SetSceneName(string name);
	void Close();
}



public class ProjectEditorWindowContainer(
	Func<ProjectEditorViewModel> viewModelFactory,
	ISceneSaver sceneSaver,
	ISolutionUsageRepository usageRepository,
	IUserLayoutProvider userLayoutProvider,
	ISolutionSessionProvider sessionProvider
) : IProjectEditorWindow
{
	public event Action<SolutionId>? Opened;
	public event Action? Closing;


	public bool IsActive => ProjectEditorWindow?.IsActive == true;
	public SolutionId? SolutionId { get; private set; }
	public ProjectEditorViewModel? ViewModel { get; private set; }
	public Window? Window => ProjectEditorWindow;

	private ProjectEditorWindow? ProjectEditorWindow { get; set; }
	private string SolutionName { get; set; } = "";
	private string SceneFileName { get; set; } = "";


	public void Open(SolutionId solutionId)
	{
		if (ProjectEditorWindow != null) throw new InvalidOperationException();

		usageRepository.MarkSolutionAsOpened(solutionId);

		ViewModel = viewModelFactory();
		ViewModel.SaveScene = ReactiveCommand.CreateFromTask(
			async () => await sceneSaver.SaveCurrentSceneAsync(),
			sessionProvider.CurrentChanged.Select(session => session != null)
		);
		ViewModel.UserLayout = userLayoutProvider.GetUserLayout(solutionId);
		ProjectEditorWindow = new ProjectEditorWindow { DataContext = ViewModel };

		ProjectEditorWindow.Closing += (_, _) => Close();
		ProjectEditorWindow.Show();

		SolutionId = solutionId;
		SolutionName = solutionId.SolutionFilePath.NameWithoutExtension;
		UpdateTitle();

		Opened?.Invoke(solutionId);
	}


	public void SetSceneName(string name)
	{
		SceneFileName = name;
		UpdateTitle();
	}


	public void Close()
	{
		if (ProjectEditorWindow == null) return;

		var window = ProjectEditorWindow;
		ProjectEditorWindow = null;

		Closing?.Invoke();
		window.Close();

		SolutionId = null;
		ViewModel = null;
		SolutionName = "";
		SceneFileName = "";
	}


	private void UpdateTitle()
	{
		ProjectEditorWindow?.Title = string.IsNullOrEmpty(SceneFileName)
			? SolutionName
			: $"{SolutionName} - {SceneFileName}";
	}
}
