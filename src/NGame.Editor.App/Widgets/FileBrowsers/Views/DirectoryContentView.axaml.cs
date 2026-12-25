using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace NGame.Editor.App.Widgets.FileBrowsers.Views;



public partial class DirectoryContentView : UserControl
{
	private DirectoryContentViewModel? _viewModel;


	public DirectoryContentView()
	{
		InitializeComponent();
	}


	protected override void OnDataContextChanged(EventArgs e)
	{
		base.OnDataContextChanged(e);
		Attach(DataContext as DirectoryContentViewModel);
	}


	protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnAttachedToVisualTree(e);
		Attach(DataContext as DirectoryContentViewModel);
	}


	protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
	{
		base.OnDetachedFromVisualTree(e);
		Attach(null);
	}


	private void Attach(DirectoryContentViewModel? viewModel)
	{
		if (ReferenceEquals(_viewModel, viewModel))
		{
			UpdateItemsPanel();
			return;
		}

		if (_viewModel != null)
		{
			_viewModel.PropertyChanged -= OnViewModelPropertyChanged;
		}

		_viewModel = viewModel;

		if (_viewModel != null)
		{
			_viewModel.PropertyChanged += OnViewModelPropertyChanged;
			UpdateItemsPanel();
		}
	}


	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == nameof(DirectoryContentViewModel.IsListView))
		{
			UpdateItemsPanel();
		}
	}


	private void UpdateItemsPanel()
	{
		if (_viewModel == null) return;

		ItemsList.ItemsPanel = _viewModel.IsListView
			? new FuncTemplate<Panel?>(() => new StackPanel())
			: new FuncTemplate<Panel?>(() => new WrapPanel());
	}
}
