using System;
using NGameEditor.App.Widgets.SceneHierarchies.Services;
using NGameEditor.App.Widgets.UserLayouts.Services;
using NGameEditor.App.Windows.Launcher.Data;
using NGameEditor.App.Windows.Launcher.Services;
using ReactiveUI;

namespace NGameEditor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;



public interface IProjectEditorWindow
{
	event Action<ProjectId> Opened;
	event Action Closing;

	bool IsActive { get; }
	ProjectId? ProjectId { get; }
	ProjectEditorViewModel? ViewModel { get; }

	void Open(ProjectId projectId);
	void SetSceneName(string name);
	void Close();
}



public class ProjectEditorWindowContainer(
	Func<ProjectEditorViewModel> viewModelFactory,
	ISceneSaver sceneSaver,
	IProjectUsageRepository projectUsageRepository,
	IUserLayoutProvider userLayoutProvider
) : IProjectEditorWindow
{
	public event Action<ProjectId>? Opened;
	public event Action? Closing;


	public bool IsActive => ProjectEditorWindow?.IsActive == true;
	public ProjectId? ProjectId { get; private set; }
	public ProjectEditorViewModel? ViewModel { get; private set; }

	private ProjectEditorWindow? ProjectEditorWindow { get; set; }
	private string ProjectName { get; set; } = "";
	private string SceneFileName { get; set; } = "";


	public void Open(ProjectId projectId)
	{
		if (ProjectEditorWindow != null) throw new InvalidOperationException();

		projectUsageRepository.MarkProjectAsOpened(projectId);

		ViewModel = viewModelFactory();
		ViewModel.SaveScene = ReactiveCommand.Create(sceneSaver.SaveCurrentScene);
		ViewModel.UserLayout = userLayoutProvider.GetUserLayout(projectId);
		ProjectEditorWindow = new ProjectEditorWindow { DataContext = ViewModel };

		ProjectEditorWindow.Closing += (_, _) => Close();
		ProjectEditorWindow.Show();

		ProjectId = projectId;
		ProjectName = projectId.ProjectFilePath.NameWithoutExtension;
		UpdateTitle();

		Opened?.Invoke(projectId);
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
	}


	private void UpdateTitle()
	{
		if (ProjectEditorWindow == null) return;

		ProjectEditorWindow.Title =
			string.IsNullOrEmpty(SceneFileName)
				? ProjectName
				: $"{ProjectName} - {SceneFileName}";
	}
}
