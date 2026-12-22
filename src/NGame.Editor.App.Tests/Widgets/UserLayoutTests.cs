using AwesomeAssertions;
using NGame.Editor.App.Widgets;
using NGame.Editor.App.Widgets.UserLayouts.Data;
using NGame.Editor.App.Widgets.UserLayouts.EditorTabViews;
using NGame.Editor.App.Widgets.UserLayouts.UserLayoutViews;

namespace NGame.Editor.App.Tests.Widgets;



public class UserLayoutTests
{
	private static readonly WidgetId Hierarchy = new("Hierarchy");
	private static readonly WidgetId Scene = new("Scene");
	private static readonly WidgetId Logs = new("Logs");


	[Fact]
	public void AddsATabWithTheWidgetView()
	{
		var store = CreateStore();
		var section = new EditorTabControlViewModel(store);

		var tab = section.AddTab(Scene);

		tab.Should().NotBeNull();
		tab!.Section.Should().BeSameAs(section);
		section.Tabs.Should().ContainSingle().Which.WidgetId.Should().Be(Scene);
		section.SelectedTab.Should().BeSameAs(tab);
		section.Content.Should().BeOfType<TestView>().Which.DisplayName.Should().Be("Scene");
	}


	[Fact]
	public void RefusesToAddTheSameWidgetTwice()
	{
		var store = CreateStore();
		var section = new EditorTabControlViewModel(store);

		section.AddTab(Scene);
		var duplicate = section.AddTab(Scene);

		duplicate.Should().BeNull();
		section.Tabs.Should().ContainSingle();
	}


	[Fact]
	public void RefusesToAddAnUnregisteredWidget()
	{
		var store = CreateStore();
		var section = new EditorTabControlViewModel(store);

		var tab = section.AddTab(new WidgetId("Unknown"));

		tab.Should().BeNull();
		section.Tabs.Should().BeEmpty();
	}


	[Fact]
	public void OffersTheWidgetsTheSectionDoesNotShow()
	{
		var store = CreateStore();
		var section = new EditorTabControlViewModel(store);
		section.AddTab(Scene);

		section.AvailableWidgets.Select(choice => choice.DisplayName)
				.Should().Equal("Hierarchy", "Logs");
	}


	[Fact]
	public void MovesATabToAnotherSection()
	{
		var store = CreateStore();
		var source = new EditorTabControlViewModel(store);
		var target = new EditorTabControlViewModel(store);
		source.AddTab(Hierarchy);
		source.AddTab(Scene);
		target.AddTab(Logs);

		var tab = source.Tabs[1];

		target.MoveTabHere(tab, 0);

		source.Tabs.Should().ContainSingle().Which.WidgetId.Should().Be(Hierarchy);
		target.Tabs[0].Should().BeSameAs(tab);
		target.SelectedTab.Should().BeSameAs(tab);
		tab.Section.Should().BeSameAs(target);
	}


	[Fact]
	public void RefusesToMoveAWidgetTheSectionAlreadyShows()
	{
		var store = CreateStore();
		var source = new EditorTabControlViewModel(store);
		var target = new EditorTabControlViewModel(store);
		source.AddTab(Scene);
		target.AddTab(Scene);

		var tab = source.Tabs[0];

		target.MoveTabHere(tab, 0);

		tab.Section.Should().BeSameAs(source);
		source.Tabs.Should().ContainSingle();
		target.Tabs.Should().ContainSingle().Which.Section.Should().BeSameAs(target);
	}


	[Fact]
	public void RemovesASectionWithoutTabs()
	{
		var store = CreateStore();
		var (source, sourceDivision) = CreateSection(store, Hierarchy);
		var (target, targetDivision) = CreateSection(store, Scene);
		var list = new DivisionListViewModel(
				DivisionOrientation.Horizontal,
				[sourceDivision, targetDivision]
		);

		target.MoveTabHere(source.Tabs[0], 0);

		list.Items.Should().ContainSingle().Which.Should().BeSameAs(targetDivision);
	}


	[Fact]
	public void CollapsesAParentListWithOneSectionLeft()
	{
		var store = CreateStore();
		var (top, topDivision) = CreateSection(store, Logs);
		var (left, leftDivision) = CreateSection(store, Hierarchy);
		var (right, rightDivision) = CreateSection(store, Scene);
		var bottom = new DivisionListViewModel(
				DivisionOrientation.Horizontal,
				[leftDivision, rightDivision]
		);
		var bottomDivision = new DivisionViewModel(bottom) { Size = 100d };
		var root = new DivisionListViewModel(
				DivisionOrientation.Vertical,
				[topDivision, bottomDivision]
		);

		top.MoveTabHere(right.Tabs[0], 0);

		root.Items.Should().HaveCount(2);
		root.Items[1].Should().BeSameAs(leftDivision);
		leftDivision.Size.Should().Be(100d);
		leftDivision.Owner.Should().BeSameAs(root);
		left.Tabs.Should().ContainSingle();
	}


	[Fact]
	public void SplitsTheSectionOnTheDroppedSide()
	{
		var store = CreateStore();
		var (target, targetDivision) = CreateSection(store, Scene);
		var (source, sourceDivision) = CreateSection(store, Hierarchy);
		var root = new DivisionListViewModel(
				DivisionOrientation.Vertical,
				[targetDivision, sourceDivision]
		);

		var tab = source.Tabs[0];

		target.SplitWith(tab, DropSide.Left);

		var list = SplitListOf(root);
		list.Orientation.Should().Be(DivisionOrientation.Horizontal);
		list.Items.Should().HaveCount(2);

		list.Items[0].Content.Should().BeOfType<EditorTabControlViewModel>()
				.Which.Tabs.Should().ContainSingle().Which.Should().BeSameAs(tab);

		list.Items[1].Content.Should().BeSameAs(target);
		tab.Section.Should().BeSameAs(list.Items[0].Content);
	}


	[Fact]
	public void SplitsVerticallyWhenDroppedAtTheBottom()
	{
		var store = CreateStore();
		var (target, targetDivision) = CreateSection(store, Scene);
		var (source, sourceDivision) = CreateSection(store, Hierarchy);
		var root = new DivisionListViewModel(
				DivisionOrientation.Vertical,
				[targetDivision, sourceDivision]
		);

		var tab = source.Tabs[0];

		target.SplitWith(tab, DropSide.Bottom);

		var list = SplitListOf(root);
		list.Orientation.Should().Be(DivisionOrientation.Vertical);
		list.Items[0].Content.Should().BeSameAs(target);
		list.Items[1].Content.Should().BeOfType<EditorTabControlViewModel>()
				.Which.Tabs.Should().ContainSingle().Which.Should().BeSameAs(tab);
	}


	[Fact]
	public void HalvesTheSizeWhenSplitting()
	{
		var store = CreateStore();
		var (target, targetDivision) = CreateSection(store, Scene);
		var (source, sourceDivision) = CreateSection(store, Hierarchy);
		targetDivision.Size = 200d;
		var root = new DivisionListViewModel(
				DivisionOrientation.Vertical,
				[targetDivision, sourceDivision]
		);

		target.SplitWith(source.Tabs[0], DropSide.Top);

		var split = root.Items.Should().ContainSingle().Which;
		split.Size.Should().Be(200d);

		var list = SplitListOf(root);
		list.Items.Select(item => item.Size).Should().Equal(100d, 100d);
	}


	[Fact]
	public void MapsAnEditedLayoutToJsonAndBack()
	{
		var store = CreateStore();
		var (section, division) = CreateSection(store, Hierarchy, Scene);
		division.Size = 2d;
		var root = new DivisionListViewModel(DivisionOrientation.Vertical, [division]);
		var mapper = new UserLayoutMapper(store);

		var jsonModel = mapper.MapToJsonModel(new UserLayoutViewModel(root));

		jsonModel.Root.Orientation.Should().Be(DivisionOrientation.Vertical);
		jsonModel.Root.DivisionViews.Should().ContainSingle();
		jsonModel.Root.DivisionViews[0].Tabs.Select(tab => tab.WidgetId)
				.Should().Equal(Hierarchy, Scene);

		var mappedBack = mapper.MapToViewModel(jsonModel.Root);
		var mappedSection = mappedBack.Items[0].Content.Should()
				.BeOfType<EditorTabControlViewModel>().Subject;

		mappedSection.Tabs.Select(tab => tab.WidgetId).Should().Equal(Hierarchy, Scene);
		mappedSection.SelectedTab.Should().BeSameAs(mappedSection.Tabs[0]);
	}


	private static DivisionListViewModel SplitListOf(DivisionListViewModel root) =>
			root.Items.Should().ContainSingle()
					.Which.Content.Should().BeOfType<DivisionListViewModel>()
					.Subject;


	private static (EditorTabControlViewModel Section, DivisionViewModel Division) CreateSection(
			IWidgetStore store,
			params WidgetId[] widgetIds
	)
	{
		var section = new EditorTabControlViewModel(store);
		foreach (var widgetId in widgetIds) section.AddTab(widgetId);

		return (section, new DivisionViewModel(section));
	}


	private static WidgetStore CreateStore()
	{
		var store = new WidgetStore();
		store.RegisterWidget(Hierarchy, new TestView("Hierarchy"));
		store.RegisterWidget(Scene, new TestView("Scene"));
		store.RegisterWidget(Logs, new TestView("Logs"));
		return store;
	}



	private class TestView(string displayName) : IEditorView
	{
		public string DisplayName { get; } = displayName;
	}
}
