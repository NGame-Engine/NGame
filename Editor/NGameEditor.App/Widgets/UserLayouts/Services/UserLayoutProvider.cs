using NGameEditor.App.Widgets.UserLayouts.Data;
using NGameEditor.App.Widgets.UserLayouts.UserLayoutViews;
using NGameEditor.App.Windows.Launcher.Data;

namespace NGameEditor.App.Widgets.UserLayouts.Services;



public interface IUserLayoutProvider
{
	UserLayoutViewModel GetUserLayout(SolutionId solutionId);
	void SaveUserLayout(UserLayoutViewModel viewModel, SolutionId solutionId);
}



public class UserLayoutProvider(
	IUserLayoutRepository userLayoutRepository,
	IUserLayoutMapper userLayoutMapper
) : IUserLayoutProvider
{
	public UserLayoutViewModel GetUserLayout(SolutionId solutionId)
	{
		var jsonModel =
			userLayoutRepository.GetLayoutForProject(solutionId)
			?? UserLayoutDefault.JsonModel;


		var divisionListViewModel = userLayoutMapper.MapToViewModel(jsonModel.Root);
		return new UserLayoutViewModel(divisionListViewModel);
	}


	public void SaveUserLayout(UserLayoutViewModel viewModel, SolutionId solutionId)
	{
		var jsonModel = userLayoutMapper.MapToJsonModel(viewModel);
		userLayoutRepository.SaveLayoutForProject(solutionId, jsonModel);
	}
}
