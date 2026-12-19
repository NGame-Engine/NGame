using System.Collections.Generic;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;

namespace NGame.Editor.App.Widgets.UserLayouts.Data;



public class UserLayoutJsonModel
{
	public required ContentJsonModel Root { get; init; }
}



public class ContentJsonModel
{
	public required ContentType Type { get; init; }
	public double Size { get; init; } = 1d;

	public DivisionOrientation Orientation { get; init; }
	public List<ContentJsonModel> DivisionViews { get; init; } = [];

	public List<WidgetJsonModel> Tabs { get; init; } = [];
}



public enum ContentType
{
	DivisionView,
	TabView
}



public class WidgetJsonModel
{
	public required WidgetId WidgetId { get; init; }
}
