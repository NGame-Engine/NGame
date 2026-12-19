using System;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Progress.Data;



public sealed class EditorProcess : ReactiveObject, IDisposable
{
	private readonly Action<EditorProcess> _dispose;
	private double? _progress;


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
		_progress = progress;
	}


	public string Title { get; }
	public string SubTitle { get; }

	public double? Progress
	{
		get => _progress;
		private set => this.RaiseAndSetIfChanged(ref _progress, value);
	}


	public void UpdateProgress(double? progress) => Progress = progress;


	public void Dispose() => _dispose(this);
}
