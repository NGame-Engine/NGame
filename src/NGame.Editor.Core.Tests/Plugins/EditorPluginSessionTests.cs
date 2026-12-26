using System.Numerics;
using AwesomeAssertions;
using NGame.Editor;
using NGame.Editor.Core.Icons;
using NGame.Editor.Core.Plugins;
using NSubstitute;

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
	public void ResolvesServicesFromTheEditor()
	{
		var colorPicker = Substitute.For<IColorPicker>();
		var services = Substitute.For<IServiceProvider>();
		services.GetService(typeof(IColorPicker)).Returns(colorPicker);
		using var session = new EditorPluginSession(services);

		session.GetService<IColorPicker>().Should().BeSameAs(colorPicker);
		session.GetService<TypeEditorContext>().Should().BeNull();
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


	[Fact]
	public void LetsLaterIconRegistrationsOverwriteEarlierOnes()
	{
		var icons = new EditorIconLibrary();
		using var session = new EditorPluginSession(icons: icons);
		var first = new byte[] { 1 };
		var second = new byte[] { 2 };

		session.RegisterIcon(EditorIconKind.Asset, "Game.Asset", first);
		session.RegisterIcon(EditorIconKind.Asset, "Game.Asset", second);

		icons.Find(EditorIconKind.Asset, "Game.Asset").Should().BeSameAs(second);
	}


	[Fact]
	public void MatchesFileIconsAndPreviewsCaseInsensitively()
	{
		var icons = new EditorIconLibrary();
		using var session = new EditorPluginSession(icons: icons);
		var bytes = new byte[] { 1 };
		EditorPreviewProvider first = _ => Task.FromResult<byte[]?>(null);
		EditorPreviewProvider second = _ => Task.FromResult<byte[]?>(null);

		session.RegisterIcon(EditorIconKind.File, ".cs", bytes);
		session.RegisterFilePreviewProvider("PNG", first);
		session.RegisterFilePreviewProvider(".png", second);
		session.RegisterAssetFileExtension("PNG", "Game.Texture");

		icons.Find(EditorIconKind.File, ".CS").Should().BeSameAs(bytes);
		session.FindFilePreviewProvider("png").Should().BeSameAs(second);
		session.FindAssetPreviewProvider(".png").Should().BeNull();
		session.FindAssetDiscriminatorForExtension(".png").Should().Be("Game.Texture");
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
