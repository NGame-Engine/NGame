using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using Avalonia.Controls;
using Avalonia.Input;
using NGame.Editor.App.Widgets.SceneRenderers.Services;

namespace NGame.Editor.App.Widgets.SceneRenderers.Views;



public partial class SceneRenderView : UserControl
{
	private readonly HashSet<Key> _pressedKeys = [];

	private SceneRenderViewModel _sceneRenderViewModel = null!;
	private ScenePreviewRenderer _renderer = null!;


	public SceneRenderView()
	{
		InitializeComponent();
	}


	protected override void OnInitialized()
	{
		base.OnInitialized();

		Focusable = true;

		_sceneRenderViewModel = (SceneRenderViewModel)DataContext!;

		_renderer = new ScenePreviewRenderer(_sceneRenderViewModel);
		RendererBorder.Child = _renderer;

		_sceneRenderViewModel.UpdateVisuals = () => _renderer.InvalidateVisual();
		_sceneRenderViewModel.PropertyChanged += OnViewModelChanged;
	}


	protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
	{
		base.OnDetachedFromVisualTree(e);
		_sceneRenderViewModel.PropertyChanged -= OnViewModelChanged;
	}


	protected override void OnKeyDown(KeyEventArgs e)
	{
		_pressedKeys.Add(e.Key);
		UpdateKeyReaction();
	}


	protected override void OnKeyUp(KeyEventArgs e)
	{
		_pressedKeys.Remove(e.Key);
	}


	private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e) =>
		_renderer.InvalidateVisual();


	private void UpdateKeyReaction()
	{
		var direction = Vector2.Zero;

		if (_pressedKeys.Contains(Key.A)) direction.X--;
		if (_pressedKeys.Contains(Key.D)) direction.X++;
		if (_pressedKeys.Contains(Key.W)) direction.Y++;
		if (_pressedKeys.Contains(Key.S)) direction.Y--;


		_sceneRenderViewModel.MoveCamera?.Execute(direction).Subscribe();
	}
}
