using System;
using System.Reactive.Disposables;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;



public abstract class CustomEditorViewModel(string label) : ReactiveObject, IDisposable
{
	public string Label { get; } = label;

	public bool HasLabel => !string.IsNullOrEmpty(Label);

	public CompositeDisposable Disposables { get; } = new();

	public virtual void Dispose() => Disposables.Dispose();
}
