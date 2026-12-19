using System;

namespace NGame.Editor.App.Windows.About.AboutWindows;



public interface IAboutWindow
{
	void Open();
	void Close();
}



public class AboutWindowContainer(
	AboutWindowViewModel aboutWindowViewModel
) : IAboutWindow
{
	private AboutWindow? AboutWindow { get; set; }


	public void Open()
	{
		if (AboutWindow != null) throw new InvalidOperationException();

		AboutWindow = new AboutWindow { DataContext = aboutWindowViewModel };
		AboutWindow.Show();
	}


	public void Close()
	{
		if (AboutWindow == null) throw new InvalidOperationException();

		AboutWindow.Close();
		AboutWindow = null;
	}
}
