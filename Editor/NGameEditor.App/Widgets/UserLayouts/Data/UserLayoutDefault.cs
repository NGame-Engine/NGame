using NGameEditor.App.Widgets.FileBrowsers.Views;
using NGameEditor.App.Widgets.Inspectors.InspectorViews;
using NGameEditor.App.Widgets.Logs.LogListWindow;
using NGameEditor.App.Widgets.SceneHierarchies.Views;
using NGameEditor.App.Widgets.SceneRenderers.Views;
using NGameEditor.App.Widgets.UserLayouts.UserLayoutViews;

namespace NGameEditor.App.Widgets.UserLayouts.Data;



public static class UserLayoutDefault
{
	public static readonly UserLayoutJsonModel JsonModel =
		new()
		{
			Root = new ContentJsonModel
			{
				Type = ContentType.DivisionView,
				Orientation = DivisionOrientation.Horizontal,
				DivisionViews =
				[
					new ContentJsonModel
					{
						Type = ContentType.DivisionView,
						Size = 2d,
						Orientation = DivisionOrientation.Vertical,
						DivisionViews =
						[
							new ContentJsonModel
							{
								Type = ContentType.DivisionView,
								Size = 2d,
								Orientation = DivisionOrientation.Horizontal,
								DivisionViews =
								[
									new ContentJsonModel
									{
										Type = ContentType.TabView,
										Tabs =
										[
											GetContentTab<HierarchyViewModel>()
										]
									},
									new ContentJsonModel
									{
										Type = ContentType.TabView,
										Tabs =
										[
											GetContentTab<SceneRenderViewModel>()
										]
									}
								]
							},
							new ContentJsonModel
							{
								Type = ContentType.TabView,
								Tabs =
								[
									GetContentTab<FileBrowserViewModel>(),
									GetContentTab<LogListViewModel>(),
								]
							}
						]
					},
					new ContentJsonModel
					{
						Type = ContentType.TabView,
						Tabs =
						[
							GetContentTab<InspectorViewModel>()
						]
					}
				]
			}
		};


	private static WidgetJsonModel GetContentTab<T>() =>
		new() { WidgetId = WidgetId.For<T>() };
}
