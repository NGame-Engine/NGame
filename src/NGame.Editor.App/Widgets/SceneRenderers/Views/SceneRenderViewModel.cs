using System.Numerics;
using NGame.Editor.Core.Preview;
using ReactiveUI;
using ReactiveUI.Primitives;

namespace NGame.Editor.App.Widgets.SceneRenderers.Views;



public class SceneRenderViewModel : ReactiveObject, IEditorView
{
	public string DisplayName => "Scene";

	public ScenePreview? Preview
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}


	public Vector2 CameraOffset
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}


	public ReactiveCommand<Vector2, RxVoid>? MoveCamera { get; set; }
	public Action UpdateVisuals { get; set; } = () => { };
}
