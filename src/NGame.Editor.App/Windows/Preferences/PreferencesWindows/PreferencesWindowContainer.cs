using NGame.Editor.App.EditorIcons;
using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;
using NGame.Editor.Core.Icons;

namespace NGame.Editor.App.Windows.Preferences.PreferencesWindows;



public interface IPreferencesWindow
{
	void Open();
	void Close();
}



public class PreferencesWindowContainer(
	IProjectEditorWindow projectEditorWindow,
	IIconSetsPreferencesRepository iconSetsPreferencesRepository,
	IEditorIconLibrary iconLibrary
) : IPreferencesWindow
{
	private PreferencesWindow? PreferencesWindow { get; set; }


	public void Open()
	{
		if (PreferencesWindow != null)
		{
			PreferencesWindow.Activate();
			return;
		}

		var window = new PreferencesWindow();
		window.DataContext = new PreferencesWindowViewModel(
			iconSetsPreferencesRepository,
			iconLibrary,
			() => window.Close()
		);
		window.Closed += (_, _) => PreferencesWindow = null;
		PreferencesWindow = window;

		var owner = projectEditorWindow.Window;
		if (owner != null)
		{
			window.Show(owner);
		}
		else
		{
			window.Show();
		}
	}


	public void Close()
	{
		PreferencesWindow?.Close();
		PreferencesWindow = null;
	}
}
