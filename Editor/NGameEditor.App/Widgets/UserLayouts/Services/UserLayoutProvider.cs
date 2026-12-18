using NGameEditor.App.Widgets.UserLayouts.Data;
using NGameEditor.App.Widgets.UserLayouts.UserLayoutViews;
using NGameEditor.App.Windows.Launcher.Data;

namespace NGameEditor.App.Widgets.UserLayouts.Services;



public interface IUserLayoutProvider
{
	UserLayoutViewModel GetUserLayout(ProjectId projectId);
	void SaveUserLayout(UserLayoutViewModel viewModel, ProjectId projectId);
}



public class UserLayoutProvider(
	IUserLayoutRepository userLayoutRepository,
	IUserLayoutMapper userLayoutMapper
) : IUserLayoutProvider
{
	public UserLayoutViewModel GetUserLayout(ProjectId projectId)
	{
		var jsonModel =
			userLayoutRepository.GetLayoutForProject(projectId)
			?? UserLayoutDefault.JsonModel;


		var divisionListViewModel = userLayoutMapper.MapToViewModel(jsonModel.Root);
		return new UserLayoutViewModel(divisionListViewModel);
	}


	public void SaveUserLayout(UserLayoutViewModel viewModel, ProjectId projectId)
	{
		var jsonModel = userLayoutMapper.MapToJsonModel(viewModel);
		userLayoutRepository.SaveLayoutForProject(projectId, jsonModel);
	}
}
