using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ProjectEditor.Widgets.TopBarMenus;



public class MenuViewModel : ReactiveObject
{
	public ICommand? SaveScene { get; set; }
	public ICommand? ReloadProject { get; set; }
	public ICommand? OpenProjectSettings { get; set; }
	public ICommand? OpenAboutWindow { get; set; }
	public ICommand? OpenDocumentation { get; set; }
	public ICommand? OpenGame { get; set; }
	public ICommand? CloseGame { get; set; }
	public ICommand? OpenPreferences { get; set; }
	public ICommand? Exit { get; set; }

	public IReadOnlyList<RecentGameViewModel> RecentGames
	{
		get;
		private set => this.RaiseAndSetIfChanged(ref field, value);
	} = [];


	public void SetRecentGames(IEnumerable<RecentGameViewModel> recentGames) =>
		RecentGames = recentGames.ToList();
}
