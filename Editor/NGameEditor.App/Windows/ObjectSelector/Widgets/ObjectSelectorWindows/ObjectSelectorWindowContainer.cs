using NGameEditor.App.Windows.SolutionEditor.Widgets.SolutionEditorWindows;

namespace NGameEditor.App.Windows.ObjectSelector.Widgets.ObjectSelectorWindows;



public class ObjectSelectorWindowContainer(
	ObjectSelectorViewModel objectSelectorViewModel,
	ISolutionEditorWindow solutionEditorWindow
) : IObjectSelectorWindow
{
	private ObjectSelectorWindow? ObjectSelectorWindow { get; set; }


	public void Open()
	{
		if (solutionEditorWindow.IsActive == false) return;


		if (ObjectSelectorWindow == null)
		{
			ObjectSelectorWindow = new ObjectSelectorWindow { DataContext = objectSelectorViewModel };
			ObjectSelectorWindow.Closed += (_, _) => Close();
			solutionEditorWindow.Closing += () => ObjectSelectorWindow?.Close();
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
