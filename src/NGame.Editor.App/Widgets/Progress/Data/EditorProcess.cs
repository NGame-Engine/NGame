using System;

namespace NGame.Editor.App.Widgets.Progress.Data;



public sealed class EditorProcess : IDisposable
{
	private readonly Action<EditorProcess> _dispose;


	internal EditorProcess(
		string title,
		string subTitle,
		double? progress,
		Action<EditorProcess> dispose
	)
	{
		_dispose = dispose;
		Title = title;
		SubTitle = subTitle;
		Progress = progress;
	}


	public event Action<double?>? ProgressUpdated;

	public string Title { get; }
	public string SubTitle { get; }
	public double? Progress { get; private set; }


	public void UpdateProgress(double? progress)
	{
		Progress = progress;
		ProgressUpdated?.Invoke(Progress);
	}


	public void Dispose()
	{
		_dispose(this);
	}
}
