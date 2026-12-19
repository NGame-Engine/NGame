using System;
using System.Linq;
using NGame.Editor.App.Widgets.UserLayouts.EditorTabViews;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;

namespace NGame.Editor.App.Widgets.UserLayouts.Data;



public interface IUserLayoutMapper
{
	DivisionListViewModel MapToViewModel(ContentJsonModel contentJsonModel);
	UserLayoutJsonModel MapToJsonModel(UserLayoutViewModel userLayoutViewModel);
}



public class UserLayoutMapper(IWidgetStore widgetStore) : IUserLayoutMapper
{
	#region JsonToViewModel

	public DivisionListViewModel MapToViewModel(ContentJsonModel contentJsonModel)
	{
		var divisionOrientation = contentJsonModel.Orientation;

		var divisionViewModels =
			contentJsonModel
				.DivisionViews
				.Select(jsonModel =>
					new DivisionViewModel(MapContentJsonModel(jsonModel))
					{
						Size = jsonModel.Size
					}
				);

		return new DivisionListViewModel(divisionOrientation, divisionViewModels);
	}


	private DivisionViewContentBase MapContentJsonModel(ContentJsonModel contentJsonModel) =>
		contentJsonModel switch
		{
			{ Type: ContentType.TabView } => MapToTabControl(contentJsonModel),
			{ Type: ContentType.DivisionView } => MapToViewModel(contentJsonModel),
			_ => throw new IndexOutOfRangeException($"{contentJsonModel.Type}")
		};


	private EditorTabControlViewModel MapToTabControl(ContentJsonModel contentJsonModel) =>
		new() { Tabs = [.. contentJsonModel.Tabs.Select(MapToTabView)] };


	private EditorTabViewModel MapToTabView(WidgetJsonModel jsonModel)
	{
		var widgetId = jsonModel.WidgetId;
		var widget = widgetStore.GetWidget(widgetId);
		return new EditorTabViewModel(widgetId, widgetId.Id, widget);
	}

	#endregion

	#region ViewModelToJson

	public UserLayoutJsonModel MapToJsonModel(UserLayoutViewModel userLayoutViewModel) =>
		new() { Root = MapListViewModel(userLayoutViewModel.Root, 1d) };


	private ContentJsonModel MapListViewModel(DivisionListViewModel divisionListViewModel, double size) =>
		new()
		{
			Type = ContentType.DivisionView,
			Size = size,
			Orientation = divisionListViewModel.Orientation,
			DivisionViews =
				divisionListViewModel
					.Items
					.Select(x => MapContent(x.Content, x.Size))
					.ToList()
		};


	private ContentJsonModel MapContent(DivisionViewContentBase divisionViewContent, double size) =>
		divisionViewContent switch
		{
			DivisionListViewModel division => MapListViewModel(division, size),
			EditorTabControlViewModel tabControl => MapTabViewModel(tabControl, size),
			_ => throw new IndexOutOfRangeException(
				$"Unknown DivisionViewContentBase {divisionViewContent.GetType()}"
			)
		};


	private static ContentJsonModel MapTabViewModel(EditorTabControlViewModel editorTabControlViewModel, double size) =>
		new()
		{
			Type = ContentType.TabView,
			Size = size,
			Tabs =
				editorTabControlViewModel
					.Tabs
					.Select(x =>
						new WidgetJsonModel { WidgetId = x.WidgetId }
					)
					.ToList()
		};

	#endregion
}
