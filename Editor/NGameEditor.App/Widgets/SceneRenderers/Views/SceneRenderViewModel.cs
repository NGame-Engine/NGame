using System;
using System.Drawing;
using System.Numerics;
using System.Reactive;
using NGameEditor.Bridge.InterProcessCommunication;
using ReactiveUI;

namespace NGameEditor.App.Widgets.SceneRenderers.Views;



public class SceneRenderViewModel : ReactiveObject
{
	public MemoryFileWrapper? MemoryFileWrapper { get; set; }
	public Size? Size { get; set; }
	public ReactiveCommand<Vector2, Unit>? MoveCamera { get; set; }
	public Action UpdateVisuals { get; set; } = () => { };
}
