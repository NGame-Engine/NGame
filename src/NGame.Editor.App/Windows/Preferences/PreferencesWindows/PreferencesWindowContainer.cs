using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGame.Editor.App.Windows.Preferences.PreferencesWindows;



public interface IPreferencesWindow
{
	void Open();
	void Close();
}



public class PreferencesWindowContainer(
	IProjectEditorWindow projectEditorWindow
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

		PreferencesWindow = new PreferencesWindow();
		PreferencesWindow.Closed += (_, _) => PreferencesWindow = null;

		var owner = projectEditorWindow.Window;
		if (owner != null)
		{
			PreferencesWindow.Show(owner);
		}
		else
		{
			PreferencesWindow.Show();
		}
	}


	public void Close()
	{
		PreferencesWindow?.Close();
		PreferencesWindow = null;
	}
}
