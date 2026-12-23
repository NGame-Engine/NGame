using System.Numerics;
using AwesomeAssertions;
using NGame.Editor;
using NGame.Editor.Core.Plugins;

namespace NGame.Editor.Core.Tests.Plugins;



public class EditorPluginSessionTests
{
	[Fact]
	public void RegistersAndCreatesATypeEditor()
	{
		using var session = new EditorPluginSession();
		var expectedView = new object();

		session.RegisterTypeEditor(
			typeof(Vector3),
			context =>
			{
				context.Label.Should().Be("Position");
				return expectedView;
			}
		);

		session.IsCustomized(typeof(Vector3)).Should().BeTrue();
		session.IsCustomized(typeof(Vector2)).Should().BeFalse();

		var context = new TypeEditorContext(typeof(Vector3), "Position", null!);
		session.CreateView(typeof(Vector3), context).Should().BeSameAs(expectedView);
	}


	[Fact]
	public void RejectsASecondEditorForTheSameType()
	{
		using var session = new EditorPluginSession();
		session.RegisterTypeEditor(typeof(Vector3), _ => new object());

		var register = () =>
			session.RegisterTypeEditor(typeof(Vector3), _ => new object());

		register.Should().Throw<InvalidOperationException>();
	}


	[Theory]
	[InlineData(1, 1, 1, 1, true)]
	[InlineData(1, 2, 1, 2, true)]
	[InlineData(1, 2, 1, 1, false)]
	[InlineData(1, 1, 2, 0, false)]
	[InlineData(2, 0, 1, 3, false)]
	[InlineData(0, 5, 0, 0, true)]
	public void AppliesDirectionalVersionCompatibility(
		int pluginMajor,
		int pluginMinor,
		int editorMajor,
		int editorMinor,
		bool expected
	)
	{
		var pluginVersion = new Version(pluginMajor, pluginMinor, 0);
		var editorVersion = new Version(editorMajor, editorMinor, 0);

		EditorApiCompatibility.IsSupported(pluginVersion, editorVersion)
			.Should().Be(expected);
	}
}
