using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NGame.Editor.App.Widgets;

namespace NGame.Editor.App.Widgets.UserLayouts.Data;



public record WidgetEntry(WidgetId Id, IEditorView View);



public interface IWidgetStore
{
	IReadOnlyList<WidgetEntry> Widgets { get; }

	void RegisterWidget(WidgetId key, IEditorView content);
	bool TryGetWidget(WidgetId key, [NotNullWhen(true)] out IEditorView? content);
}



public class WidgetStore : IWidgetStore
{
	private readonly Dictionary<WidgetId, IEditorView> _views = [];


	public IReadOnlyList<WidgetEntry> Widgets =>
			[.. _views.Select(entry => new WidgetEntry(entry.Key, entry.Value))];


	public void RegisterWidget(WidgetId key, IEditorView content) =>
			_views.Add(key, content);


	public bool TryGetWidget(WidgetId key, [NotNullWhen(true)] out IEditorView? content) =>
			_views.TryGetValue(key, out content);
}
