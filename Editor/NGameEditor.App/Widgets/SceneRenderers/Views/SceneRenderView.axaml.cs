using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using NGameEditor.App.Widgets.SceneRenderers.Services;
using Size = System.Drawing.Size;
using Vector = Avalonia.Vector;

namespace NGameEditor.App.Widgets.SceneRenderers.Views;



public partial class SceneRenderView : UserControl
{
	public SceneRenderView()
	{
		InitializeComponent();
	}


	protected override void OnInitialized()
	{
		Focusable = true;


		_sceneRenderViewModel = (SceneRenderViewModel)DataContext!;

		var size = _sceneRenderViewModel.Size;
		var bounds = new Rect(0, 0, size!.Value.Width, size.Value.Height);

		var memoryFileWrapper = _sceneRenderViewModel.MemoryFileWrapper;

		_writeableBitmap = new WriteableBitmap(
			Map(size.Value),
			Vector.One * 96,
			PixelFormats.Rgb24,
			AlphaFormat.Opaque
		);

		RendererBorder.Child = new MemoryFileRenderer(
			memoryFileWrapper,
			_writeableBitmap,
			bounds
		);

		_sceneRenderViewModel.UpdateVisuals = () => RendererBorder.Child.InvalidateVisual();
	}


	private readonly HashSet<Key> _pressedKeys = [];
	private SceneRenderViewModel _sceneRenderViewModel = null!;
	private WriteableBitmap _writeableBitmap = null!;


	private static PixelSize Map(Size size) =>
		new(size.Width, size.Height);


	protected override void OnKeyDown(KeyEventArgs e)
	{
		_pressedKeys.Add(e.Key);
		UpdateKeyReaction();
	}


	protected override void OnKeyUp(KeyEventArgs e)
	{
		_pressedKeys.Remove(e.Key);
	}


	private void UpdateKeyReaction()
	{
		var direction = Vector2.Zero;

		if (_pressedKeys.Contains(Key.A)) direction.X--;
		if (_pressedKeys.Contains(Key.D)) direction.X++;
		if (_pressedKeys.Contains(Key.W)) direction.Y++;
		if (_pressedKeys.Contains(Key.S)) direction.Y--;


		_sceneRenderViewModel.MoveCamera.Execute(direction).Subscribe();
	}
}
