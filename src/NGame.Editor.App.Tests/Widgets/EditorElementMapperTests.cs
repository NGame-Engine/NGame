using AwesomeAssertions;
using ErrorOr;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.ObjectSelector.Services;
using NGame.Editor.Core.Inspection;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class EditorElementMapperTests
{
	private readonly EditorElementMapper _mapper = new(
		Substitute.For<IObjectSelectorOpener>(),
		Substitute.For<IEditorLogger>()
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
	public void MapsAVector2ToTwoComponentInputs()
	{
		var element = new EditorElement(
			Guid.NewGuid(), EditorElementKind.Vector2, "Offset", "5;-3", [], null
		);

		var viewModel = _mapper.Map(element).Should().BeOfType<Vector2EditorViewModel>().Subject;

		viewModel.Label.Should().Be("Offset");
		viewModel.X.Should().Be("5");
		viewModel.Y.Should().Be("-3");
	}


	[Fact]
	public void MapsAVector3ToThreeComponentInputs()
	{
		var element = new EditorElement(
			Guid.NewGuid(), EditorElementKind.Vector3, "Position", "5;-3;0", [], null
		);

		var viewModel = _mapper.Map(element).Should().BeOfType<Vector3EditorViewModel>().Subject;

		viewModel.Label.Should().Be("Position");
		viewModel.X.Should().Be("5");
		viewModel.Y.Should().Be("-3");
		viewModel.Z.Should().Be("0");
	}


	[Fact]
	public void MapsAVector4ToFourComponentInputs()
	{
		var element = new EditorElement(
			Guid.NewGuid(), EditorElementKind.Vector4, "Color", "5;-3;0;1", [], null
		);

		var viewModel = _mapper.Map(element).Should().BeOfType<Vector4EditorViewModel>().Subject;

		viewModel.Label.Should().Be("Color");
		viewModel.X.Should().Be("5");
		viewModel.Y.Should().Be("-3");
		viewModel.Z.Should().Be("0");
		viewModel.W.Should().Be("1");
	}


	[Fact]
	public void MapsAListToAListEditor()
	{
		var operations = Substitute.For<IListEditorOperations>();
		var entries = new[]
		{
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null),
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null)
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
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null)
		};
		operations.BuildEntries().Returns([
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null),
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null)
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
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null)
		};
		operations.BuildEntries().Returns([
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "2", [], null),
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "", "1", [], null)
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
			FilePath = Path.Combine(Path.GetTempPath(), "project", "sheet.png.ng.json")
		};

		var element = new EditorElement(
			Guid.NewGuid(),
			EditorElementKind.AssetReference,
			"Texture",
			System.Text.Json.JsonSerializer.Serialize(info),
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
