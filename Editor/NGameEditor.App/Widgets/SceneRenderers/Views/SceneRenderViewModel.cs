using System;
using System.Numerics;
using System.Reactive;
using NGameEditor.Core.Preview;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneRenderers.Views;



public class SceneRenderViewModel : ReactiveObject
{
	private ScenePreview? _preview;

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


	public ReactiveCommand<Vector2, Unit>? MoveCamera { get; set; }
	public Action UpdateVisuals { get; set; } = () => { };
}
