using System.Reactive.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Avalonia.Controls;
using ErrorOr;
using NGame.Editor.App.NGameAvalonia;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.ObjectSelector.Services;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Inspection;
using ReactiveUI;

namespace NGame.Editor.App.Widgets.Inspectors.Services;



public interface IEditorElementMapper
{
	CustomEditorViewModel Map(EditorElement element, Action? remove = null);
}



public class EditorElementMapper(
	IObjectSelectorOpener objectSelectorOpener,
	IEditorLogger editorLogger,
	ISolutionSessionProvider sessionProvider,
	IEditorHistory history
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
			EditorElementKind.Enum => CreateEnumEditorViewModel(element),
			EditorElementKind.Text or EditorElementKind.Json => CreateTextEditorViewModel(
				element),
			EditorElementKind.List => CreateListEditorViewModel(element),
			EditorElementKind.AssetReference => CreateSelectableObjectEditorViewModel(
				element),
			EditorElementKind.Plugin => CreatePluginEditorViewModel(element),
			_ => new UnrecognizedCustomEditorViewModel(element.Label),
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

		viewModel.Disposables.Add(
			viewModel
				.WhenAnyValue(x => x.Text)
				.Skip(1)
				.Throttle(TimeSpan.FromMilliseconds(500))
				.ObserveOn(UiThreadScheduler.Capture())
				.Subscribe(_ => history.FlushPending())
		);

		viewModel.Commit = () =>
		{
			Update(element, viewModel.Text);
			history.FlushPending();
		};

		return viewModel;
	}


	private EnumEditorViewModel CreateEnumEditorViewModel(EditorElement element)
	{
		var viewModel = new EnumEditorViewModel(element.Value, element.Options, element.Label);
		var lastOption = viewModel.FindOption(element.Value);

		viewModel.Disposables.Add(
			viewModel
				.WhenAnyValue(x => x.SelectedOption)
				.Skip(1)
				.Throttle(TimeSpan.FromMilliseconds(100))
				.ObserveOn(UiThreadScheduler.Capture())
				.Where(option =>
					option != null &&
					!string.Equals(option, lastOption, StringComparison.Ordinal)
				)
				.Do(option => lastOption = option)
				.Select(option => Update(element, option))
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


	private CustomEditorViewModel CreatePluginEditorViewModel(EditorElement element)
	{
		var host = sessionProvider.Current?.Plugins;
		var valueType = element.ValueType;

		if (host == null || valueType == null)
		{
			return UnavailablePluginEditor(element, valueType);
		}

		try
		{
			var context = new TypeEditorContext(
				valueType,
				element.Label,
				new JsonValueSite(
					element.Value,
					value => Update(element, value)
				)
			);

			var view = host.CreateView(valueType, context);

			return view is Control control
				? new PluginEditorViewModel(control, element.Label)
				: UnavailablePluginEditor(element, valueType);
		}
		catch (Exception e)
		{
			editorLogger.LogError(
				"Editor plugin failed",
				$"{valueType.Name}: {e.Message}"
			);

			return new UnrecognizedCustomEditorViewModel(element.Label);
		}
	}


	private CustomEditorViewModel UnavailablePluginEditor(
		EditorElement element,
		Type? valueType
	)
	{
		editorLogger.LogError(
			"Editor plugin unavailable",
			$"No editor plugin view for '{valueType?.Name ?? element.Label}'"
		);

		return new UnrecognizedCustomEditorViewModel(element.Label);
	}


	private SelectableObjectEditorViewModel CreateSelectableObjectEditorViewModel(
		EditorElement element
	)
	{
		var info = JsonSerializer.Deserialize<AssetReferenceInfo>(element.Value!)!;

		var viewModel =
			new SelectableObjectEditorViewModel(
				Describe(info),
				element.Label
			);

		viewModel.OpenSelector = ReactiveCommand.Create(() =>
			objectSelectorOpener.Open(info, chosen =>
				{
					Update(element, JsonSerializer.Serialize(chosen));
					viewModel.ObjectName = Describe(chosen);
				}
			)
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



	private sealed class JsonValueSite(string? serializedValue, Action<string?> write)
		: IEditorValueSite
	{
		public JsonNode? Read()
		{
			if (string.IsNullOrWhiteSpace(serializedValue)) return null;

			try
			{
				return JsonNode.Parse(serializedValue);
			}
			catch (JsonException)
			{
				return null;
			}
		}


		public void Write(JsonNode? value) => write(value?.ToJsonString());
	}
}
