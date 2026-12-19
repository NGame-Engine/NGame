using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;

namespace NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;



public partial class DivisionListView : UserControl
{
	private readonly Dictionary<DivisionViewModel, ViewAndResizer> _views = [];
	private readonly HashSet<ObservableCollection<DivisionViewModel>> _subscribedCollections = [];


	public DivisionListView()
	{
		InitializeComponent();
	}


	private Orientation Orientation { get; set; } = null!;


	protected override Size ArrangeOverride(Size finalSize)
	{
		var arrangeOverride = base.ArrangeOverride(finalSize);
		RebuildLayout();
		return arrangeOverride;
	}


	private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		RebuildLayout();
	}


	private void RebuildLayout()
	{
		if (DataContext is not DivisionListViewModel viewModel) return;

		Orientation = new Orientation(viewModel.Orientation);

		if (!_subscribedCollections.Contains(viewModel.Items))
		{
			foreach (var collection in _subscribedCollections)
			{
				collection.CollectionChanged -= OnCollectionChanged;
			}

			viewModel.Items.CollectionChanged += OnCollectionChanged;
			_subscribedCollections.Add(viewModel.Items);
		}

		var viewModelsAreStillTheSame =
			viewModel.Items.ToHashSet().SetEquals(_views.Keys);

		if (!viewModelsAreStillTheSame) RecreateViews(viewModel);

		RealignViews();
	}


	private void RecreateViews(DivisionListViewModel viewModel)
	{
		MainPanel.Children.Clear();
		_views.Clear();

		DivisionViewModel? previousViewModel = null;
		foreach (var divisionViewModel in viewModel.Items)
		{
			var divisionView = new DivisionView { DataContext = divisionViewModel };

			Resizer? resizer = null;
			if (previousViewModel != null)
			{
				resizer =
					new Resizer(
						Orientation,
						previousViewModel,
						_views[previousViewModel].DivisionView,
						divisionViewModel,
						divisionView
					);

				MainPanel.Children.Add(resizer);
			}

			MainPanel.Children.Add(divisionView);

			var viewAndResizer = new ViewAndResizer(resizer, divisionView);
			_views.Add(divisionViewModel, viewAndResizer);
			previousViewModel = divisionViewModel;
		}
	}


	private void RealignViews()
	{
		var canvasSecondarySize = Orientation.GetSecondarySize(MainPanel);

		foreach (var control in MainPanel.Children)
		{
			Orientation.SetSecondarySize(control, canvasSecondarySize);
		}


		var canvasPrimarySize = Orientation.GetSize(MainPanel);
		var allChildrenSize = _views.Keys.Sum(x => x.Size);
		var sizeFactor = canvasPrimarySize / allChildrenSize;

		var offset = 0d;
		foreach (var childViewModel in _views.Keys)
		{
			var scaledSize = childViewModel.Size * sizeFactor;
			childViewModel.Size = scaledSize;
			var viewAndResizer = _views[childViewModel];

			Orientation.SetPosition(viewAndResizer.DivisionView, offset);
			Orientation.SetSize(viewAndResizer.DivisionView, scaledSize);
			viewAndResizer.Resizer?.Realign(offset, scaledSize);

			offset += scaledSize;
		}
	}


	private record ViewAndResizer(Resizer? Resizer, DivisionView DivisionView);
}
