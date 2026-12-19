using AwesomeAssertions;
using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;
using NGame.Editor.App.Widgets.Inspectors.Services;
using NGame.Editor.App.Widgets.Progress.Data;
using NGame.Editor.App.Windows.ObjectSelector.Services;
using NGame.Editor.Core.Inspection;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class CustomEditorDisposalTests
{
	[Fact]
	public void DisposingAGroupDisposesItsChildren()
	{
		var mapper = new EditorElementMapper(
			Substitute.For<IObjectSelectorOpener>(),
			Substitute.For<IEditorLogger>()
		);

		var element = EditorElement.Group(
			"Transform",
			new EditorElement(Guid.NewGuid(), EditorElementKind.Text, "Position", "1;2;3", [], null)
		);

		var group = mapper.Map(element).Should().BeOfType<StackPanelEditorViewModel>().Subject;
		var child = group.Items[0];

		group.Dispose();

		child.Disposables.IsDisposed.Should().BeTrue();
	}
}
