using NGame.Editor.App.Widgets.UserLayouts.Data;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;
using NGame.Editor.App.Windows.Launcher.Data;

namespace NGame.Editor.App.Widgets.UserLayouts.Services;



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
			userLayoutRepository.GetLayoutForSolution(solutionId)
			?? UserLayoutDefault.JsonModel;


		var divisionListViewModel = userLayoutMapper.MapToViewModel(jsonModel.Root);
		return new UserLayoutViewModel(divisionListViewModel);
	}


	public void SaveUserLayout(UserLayoutViewModel viewModel, SolutionId solutionId)
	{
		var jsonModel = userLayoutMapper.MapToJsonModel(viewModel);
		userLayoutRepository.SaveLayoutForSolution(solutionId, jsonModel);
	}
}
