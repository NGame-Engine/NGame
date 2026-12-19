using System.Collections.Generic;

namespace NGame.Editor.App.Widgets.UserLayouts.Data;



public interface IWidgetStore
{
	void RegisterWidget(WidgetId key, object content);
	object GetWidget(WidgetId key);
}



public class WidgetStore : IWidgetStore
{
	private readonly Dictionary<WidgetId, object> _views = [];


	public void RegisterWidget(WidgetId key, object content) =>
		_views.Add(key, content);


	public object GetWidget(WidgetId key) => _views[key];
}
