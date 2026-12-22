using System;
using System.Numerics;
using NGame.Editor.Core.Preview;
using ReactiveUI;
using ReactiveUI.Primitives;

namespace NGame.Editor.App.Widgets.SceneRenderers.Views;



public class SceneRenderViewModel : ReactiveObject, IEditorView
{
	private ScenePreview? _preview;

	public string DisplayName => "Scene";

	public ScenePreview? Preview
	{
		get => _preview;
		set => this.RaiseAndSetIfChanged(ref _preview, value);
	}


	private Vector2 _cameraOffset;

	public Vector2 CameraOffset
	{
		get => _cameraOffset;
		set => this.RaiseAndSetIfChanged(ref _cameraOffset, value);
	}


	public ReactiveCommand<Vector2, RxVoid>? MoveCamera { get; set; }
	public Action UpdateVisuals { get; set; } = () => { };
}
