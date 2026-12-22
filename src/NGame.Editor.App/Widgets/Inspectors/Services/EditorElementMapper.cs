using System.Reactive.Linq;
using System.Text.Json;
using ErrorOr;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.ObjectSelector.Services;
using NGame.Editor.Core.Inspection;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.Services;



public interface IEditorElementMapper
{
	CustomEditorViewModel Map(EditorElement element, Action? remove = null);
}



public class EditorElementMapper(
	IObjectSelectorOpener objectSelectorOpener,
	IEditorLogger editorLogger
) : IEditorElementMapper
{
	public CustomEditorViewModel Map(EditorElement element, Action? remove = null)
	{
		return element.Kind switch
		{
			EditorElementKind.Group => new StackPanelEditorViewModel(
				element.Children.Select(x => Map(x)),
				element.Label,
				remove == null ? null : ReactiveCommand.Create(remove)
			),
			EditorElementKind.Bool => CreateCheckBoxEditorViewModel(element),
			EditorElementKind.Text or EditorElementKind.Json => CreateTextEditorViewModel(element),
			EditorElementKind.Vector2 => CreateVector2EditorViewModel(element),
			EditorElementKind.Vector3 => CreateVector3EditorViewModel(element),
			EditorElementKind.Vector4 => CreateVector4EditorViewModel(element),
			EditorElementKind.List => CreateListEditorViewModel(element),
			EditorElementKind.AssetReference => CreateSelectableObjectEditorViewModel(element),
			_ => new UnrecognizedCustomEditorViewModel(element.Label)
		};
	}


	private CheckBoxEditorViewModel CreateCheckBoxEditorViewModel(EditorElement element)
	{
		var isChecked = bool.TryParse(element.Value, out var value) && value;
		var viewModel = new CheckBoxEditorViewModel(isChecked, element.Label);

		viewModel.Disposables.Add(
			viewModel
				.WhenAnyValue(x => x.IsChecked)
				.Throttle(TimeSpan.FromMilliseconds(100))
				.ObserveOn(UiThreadScheduler.Capture())
				.Select(x => Update(element, x.ToString()))
				.Subscribe()
		);

		return viewModel;
	}


	private TextEditorViewModel CreateTextEditorViewModel(EditorElement element)
	{
		var viewModel = new TextEditorViewModel(element.Value, element.Label);

		viewModel.Disposables.Add(
			viewModel
				.WhenAnyValue(x => x.Text)
				.Throttle(TimeSpan.FromMilliseconds(100))
				.ObserveOn(UiThreadScheduler.Capture())
				.Select(x => Update(element, x))
				.Subscribe()
		);

		return viewModel;
	}


	private Vector2EditorViewModel CreateVector2EditorViewModel(EditorElement element)
	{
		var parts = (element.Value ?? "").Split(';');
		var viewModel = new Vector2EditorViewModel(
			parts.ElementAtOrDefault(0) ?? "0",
			parts.ElementAtOrDefault(1) ?? "0",
			element.Label
		);

		viewModel.Disposables.Add(
			viewModel
				.WhenAnyValue(x => x.X, x => x.Y, (x, y) => $"{x};{y}")
				.Throttle(TimeSpan.FromMilliseconds(100))
				.ObserveOn(UiThreadScheduler.Capture())
				.Select(x => Update(element, x))
				.Subscribe()
		);

		return viewModel;
	}


	private Vector3EditorViewModel CreateVector3EditorViewModel(EditorElement element)
	{
		var parts = (element.Value ?? "").Split(';');
		var viewModel = new Vector3EditorViewModel(
			parts.ElementAtOrDefault(0) ?? "0",
			parts.ElementAtOrDefault(1) ?? "0",
			parts.ElementAtOrDefault(2) ?? "0",
			element.Label
		);

		viewModel.Disposables.Add(
			viewModel
				.WhenAnyValue(x => x.X, x => x.Y, x => x.Z, (x, y, z) => $"{x};{y};{z}")
				.Throttle(TimeSpan.FromMilliseconds(100))
				.ObserveOn(UiThreadScheduler.Capture())
				.Select(x => Update(element, x))
				.Subscribe()
		);

		return viewModel;
	}


	private Vector4EditorViewModel CreateVector4EditorViewModel(EditorElement element)
	{
		var parts = (element.Value ?? "").Split(';');
		var viewModel = new Vector4EditorViewModel(
			parts.ElementAtOrDefault(0) ?? "0",
			parts.ElementAtOrDefault(1) ?? "0",
			parts.ElementAtOrDefault(2) ?? "0",
			parts.ElementAtOrDefault(3) ?? "0",
			element.Label
		);

		viewModel.Disposables.Add(
			viewModel
				.WhenAnyValue(x => x.X, x => x.Y, x => x.Z, x => x.W, (x, y, z, w) => $"{x};{y};{z};{w}")
				.Throttle(TimeSpan.FromMilliseconds(100))
				.ObserveOn(UiThreadScheduler.Capture())
				.Select(x => Update(element, x))
				.Subscribe()
		);

		return viewModel;
	}


	private ListEditorViewModel CreateListEditorViewModel(EditorElement element) =>
		new(
			element.Label,
			element.Value ?? element.Children.Length.ToString(),
			element.ListEditor!,
			element.Children,
			entry => Map(entry),
			editorLogger
		);


	private SelectableObjectEditorViewModel CreateSelectableObjectEditorViewModel(EditorElement element)
	{
		var info = JsonSerializer.Deserialize<AssetReferenceInfo>(element.Value!)!;

		SelectableObjectEditorViewModel? viewModel = null;

		var openSelector = ReactiveCommand.Create(() =>
			objectSelectorOpener.Open(info, chosen =>
			{
				Update(element, JsonSerializer.Serialize(chosen));

				if (viewModel == null) return;

				viewModel.ObjectName = Describe(chosen);
			})
		);

		viewModel = new SelectableObjectEditorViewModel(
			Describe(info),
			openSelector,
			element.Label
		);

		return viewModel;
	}


	private ErrorOr<Success> Update(EditorElement element, string? value) =>
		element.Updater == null
			? Result.Success
			: element.Updater.SetValue(value).ElseDo(editorLogger.Log);


	private static string Describe(AssetReferenceInfo info) =>
		info.FilePath == null
			? "(Nothing)"
			: Path.GetFileName(info.FilePath);
}
