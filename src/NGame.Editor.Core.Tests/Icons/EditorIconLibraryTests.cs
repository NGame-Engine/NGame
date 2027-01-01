using AwesomeAssertions;
using NGame.Editor.Core.Icons;

namespace NGame.Editor.Core.Tests.Icons;



public class EditorIconLibraryTests
{
	[Fact]
	public void OrdersIconsByPreferredSources()
	{
		var library = new EditorIconLibrary();
		var first = new byte[] { 1 };
		var second = new byte[] { 2 };

		library.Register(EditorIconKind.Asset, "Game.Asset", first, "First.Plugin");
		library.Register(EditorIconKind.Asset, "Game.Asset", second, "Second.Plugin");

		library.Find(EditorIconKind.Asset, "Game.Asset").Should().BeSameAs(second);
		library
			.GetIconSources()
			.Should()
			.Equal(["First.Plugin", "Second.Plugin"]);

		library.SetPreferredSourceOrder(["Second.Plugin", "First.Plugin"]);

		library.Find(EditorIconKind.Asset, "Game.Asset").Should().BeSameAs(first);
		library
			.GetIconSources()
			.Should()
			.Equal(["Second.Plugin", "First.Plugin"]);

		var third = new byte[] { 3 };
		library.Register(EditorIconKind.Asset, "Game.Asset", third, "Third.Plugin");

		library.Find(EditorIconKind.Asset, "Game.Asset").Should().BeSameAs(third);
		library
			.GetIconSources()
			.Should()
			.Equal(["Second.Plugin", "First.Plugin", "Third.Plugin"]);
	}
}
