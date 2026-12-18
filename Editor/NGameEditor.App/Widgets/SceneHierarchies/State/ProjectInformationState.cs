using NGameEditor.Bridge.Projects;

namespace NGameEditor.App.Widgets.SceneHierarchies.State;



public class ProjectInformationState
{
	public ProjectInformation ProjectInformation { get; private set; } =
		new([], []);


	public void SetProjectInformation(ProjectInformation projectInformation)
	{
		ProjectInformation = projectInformation;
	}
}
