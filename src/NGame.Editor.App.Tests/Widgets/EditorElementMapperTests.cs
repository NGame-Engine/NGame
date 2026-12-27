using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Avalonia.Controls;
using AwesomeAssertions;
using ErrorOr;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.ObjectSelector.Services;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Inspection;
using NGame.Editor.Core.Plugins;
using NGame.Editor.Core.Projects;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class EditorElementMapperTests
{
	private readonly EditorElementMapper _mapper = new(
		Substitute.For<IObjectSelectorOpener>(),
		Substitute.For<IEditorLogger>(),
		Substitute.For<ISolutionSessionProvider>(),
		Substitute.For<IEditorHistory>()
	);


	[Fact]
	public void MapsAGroupToAStackPanel()
	{
		var element = EditorElement.Group(
			"Transform",
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "Position", "1;2;3", [], null)
		);

		var viewModel = _mapper.Map(element).Should().BeOfType<StackPanelEditorViewModel>().Subject;

		viewModel.Label.Should().Be("Transform");
		viewModel.Items.Should().ContainSingle().Which.Should().BeOfType<TextEditorViewModel>();
		viewModel.CanRemove.Should().BeFalse();
	}


	[Fact]
	public void MapsARemovableGroup()
	{
		var element = EditorElement.Group("Transform");

		var viewModel = _mapper.Map(element, () => { })
			.Should().BeOfType<StackPanelEditorViewModel>().Subject;

		viewModel.CanRemove.Should().BeTrue();
	}


	[Fact]
	public void MapsABoolToACheckBox()
	{
		var element = new EditorElement(
			Guid.NewGuid(), EditorElementKind.Bool, "Enabled", "true", [], null
		);

		var viewModel = _mapper.Map(element).Should().BeOfType<CheckBoxEditorViewModel>().Subject;

		viewModel.IsChecked.Should().BeTrue();
		viewModel.Label.Should().Be("Enabled");
	}


	[Fact]
	public void MapsAnEnumToAnEnumEditor()
	{
		var element = new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.Enum,
			"Mode",
			"Orthographic",
			[],
			null,
			options: ["Perspective", "Orthographic"]
		);

		var viewModel = _mapper.Map(element).Should().BeOfType<EnumEditorViewModel>().Subject;

		viewModel.Label.Should().Be("Mode");
		viewModel.Text.Should().Be("Orthographic");
		viewModel.Options.Should().Equal("Perspective", "Orthographic");
		viewModel.FilteredOptions.Should().Equal("Orthographic");
		viewModel.FindOption("orthographic").Should().Be("Orthographic");

		viewModel.Text = "e";
		viewModel.FilteredOptions.Should().Equal("Perspective");

		viewModel.Text = "i";
		viewModel.FilteredOptions.Should().Equal("Perspective", "Orthographic");

		viewModel.Text = "";
		viewModel.FilteredOptions.Should().Equal("Perspective", "Orthographic");

		viewModel.SelectedOption = "Perspective";
		viewModel.Text.Should().Be("Perspective");
		viewModel.FilteredOptions.Should().Equal("Perspective");
	}


	[Fact]
	public void MapsAPluginElementToThePluginView()
	{
		var updater = Substitute.For<IValueUpdater>();
		updater.SetValue(Arg.Any<string?>()).Returns(Result.Success);
		var view = new Border();
		var host = Substitute.For<IEditorPluginHost>();
		var session = Substitute.For<ISolutionSession>();
		session.Plugins.Returns(host);
		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns(session);
		TypeEditorContext? capturedContext = null;
		host.CreateView(Arg.Any<Type>(), Arg.Do<TypeEditorContext>(x => capturedContext = x))
			.Returns(view);

		var mapper = new EditorElementMapper(
			Substitute.For<IObjectSelectorOpener>(),
			Substitute.For<IEditorLogger>(),
			sessionProvider,
			Substitute.For<IEditorHistory>()
		);
		var element = new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.Plugin,
			"Position",
			JsonValue.Create("5;-3;0").ToJsonString(),
			[],
			updater,
			valueType: typeof(Vector3)
		);

		var viewModel = mapper.Map(element).Should().BeOfType<PluginEditorViewModel>().Subject;

		viewModel.View.Should().BeSameAs(view);
		capturedContext.Should().NotBeNull();
		capturedContext!.ValueType.Should().Be(typeof(Vector3));
		capturedContext.Label.Should().Be("Position");
		capturedContext.Value.Read()!.GetValue<string>().Should().Be("5;-3;0");

		capturedContext.Value.Write(JsonValue.Create("1;2;3"));

		updater.Received().SetValue(JsonValue.Create("1;2;3").ToJsonString());
	}


	[Fact]
	public void MapsAListToAListEditor()
	{
		var operations = Substitute.For<IListEditorOperations>();
		var entries = new[]
		{
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null),
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null),
		};
		var element = new EditorElement(
			Guid.NewGuid(), EditorElementKind.List, "Numbers", "2", entries, null, operations
		);

		var viewModel = _mapper.Map(element).Should().BeOfType<ListEditorViewModel>().Subject;

		viewModel.Label.Should().Be("Numbers");
		viewModel.SizeText.Should().Be("2");
		viewModel.IsExpanded.Should().BeTrue();
		viewModel.Entries.Should().HaveCount(2);
		viewModel.Entries[0].Index.Should().Be("#0");
		viewModel.Entries[0].Item.Should().BeOfType<TextEditorViewModel>()
			.Which.Text.Should().Be("1");
		viewModel.Entries[1].Index.Should().Be("#1");
	}


	[Fact]
	public void ListSizeChangeUpdatesTheOperationsAndRebuildsEntries()
	{
		var operations = Substitute.For<IListEditorOperations>();
		operations.Count.Returns(1, 2);
		operations.SetCount(2).Returns(Result.Success);

		var initialEntries = new[]
		{
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null),
		};
		operations.BuildEntries().Returns([
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null),
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null),
		]);

		var element = new EditorElement(
			Guid.NewGuid(), EditorElementKind.List, "Numbers", "1", initialEntries, null, operations
		);
		var viewModel = _mapper.Map(element).Should().BeOfType<ListEditorViewModel>().Subject;

		viewModel.SizeText = "2";
		viewModel.ApplySize();

		operations.Received().SetCount(2);
		viewModel.SizeText.Should().Be("2");
		viewModel.Entries.Should().HaveCount(2);
		viewModel.Entries[1].Index.Should().Be("#1");
		viewModel.Entries[1].Item.Should().BeOfType<TextEditorViewModel>()
			.Which.Text.Should().Be("2");
	}


	[Fact]
	public void ListMoveUpdatesTheOperationsAndRebuildsEntries()
	{
		var operations = Substitute.For<IListEditorOperations>();
		operations.Count.Returns(2);
		operations.Move(0, 1).Returns(Result.Success);

		var initialEntries = new[]
		{
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null),
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null),
		};
		operations.BuildEntries().Returns([
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null),
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null),
		]);

		var element = new EditorElement(
			Guid.NewGuid(), EditorElementKind.List, "Numbers", "2", initialEntries, null, operations
		);
		var viewModel = _mapper.Map(element).Should().BeOfType<ListEditorViewModel>().Subject;

		viewModel.MoveEntry(0, 1);

		operations.Received().Move(0, 1);
		viewModel.Entries[0].Item.Should().BeOfType<TextEditorViewModel>()
			.Which.Text.Should().Be("2");
	}


	[Fact]
	public void MapsAnAssetReferenceToASelectableObject()
	{
		var info = new AssetReferenceInfo
		{
			Discriminator = "NGame.Engine.Texture",
			TypeName = "Texture",
			FilePath = Path.Combine(Path.GetTempPath(), "project", "sheet.png.ng.json"),
		};

		var element = new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.AssetReference,
			"Texture",
			JsonSerializer.Serialize(info),
			[],
			null
		);

		var viewModel = _mapper.Map(element)
			.Should().BeOfType<SelectableObjectEditorViewModel>().Subject;

		viewModel.ObjectName.Should().Be("sheet.png.ng.json");
	}


	[Fact]
	public void MapsAnUnsupportedElement()
	{
		var element = EditorElement.Unsupported("Unrecognized component 'Some.Type'");

		_mapper.Map(element).Should().BeOfType<UnrecognizedCustomEditorViewModel>();
	}
}
