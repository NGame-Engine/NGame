using NGame.Editor.App.Windows.ProjectEditor.Widgets.ProjectEditorWindows;

namespace NGame.Editor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;



public class ObjectSelectorWindowContainer(
	ObjectSelectorViewModel objectSelectorViewModel,
	IProjectEditorWindow projectEditorWindow
) : IObjectSelectorWindow
{
	private ObjectSelectorWindow? ObjectSelectorWindow { get; set; }


	public void Open()
	{
		if (projectEditorWindow.IsActive == false) return;


		if (ObjectSelectorWindow == null)
		{
			ObjectSelectorWindow = new ObjectSelectorWindow { DataContext = objectSelectorViewModel };
			ObjectSelectorWindow.Closed += (_, _) => Close();
			projectEditorWindow.Closing += () => ObjectSelectorWindow?.Close();
		}

		ObjectSelectorWindow.Show();
	}


	public void Hide()
	{
		ObjectSelectorWindow?.Hide();
	}


	private void Close()
	{
		if (ObjectSelectorWindow == null) return;

		ObjectSelectorWindow = null;
	}
}
