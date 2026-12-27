using System.Numerics;
using AwesomeAssertions;
using NGame.Editor.Core.Icons;
using NGame.Editor.Core.Plugins;
using NGame.Editor.Core.Projects;
using NGame.Engine;
using NGame.Engine.Editor;
using NSubstitute;

namespace NGame.Editor.Core.Tests.Plugins;



public class EditorPluginDiscoveryTests
{
	[Fact]
	public void LoadsTheEngineEditorPluginFromThePluginDirectory()
	{
		var pluginAssemblyPath = typeof(NGameEngineEditorPlugin).Assembly.Location;
		var engineAssemblyPath = typeof(Transform).Assembly.Location;
		var directory = Path.Combine(
			Path.GetTempPath(),
			$"NGameEditorPluginTest-{Guid.NewGuid():N}"
		);
		var pluginDirectory = Path.Combine(directory, EditorPluginLoader.PluginDirectoryName);

		Directory.CreateDirectory(pluginDirectory);
		File.Copy(
			pluginAssemblyPath,
			Path.Combine(pluginDirectory, Path.GetFileName(pluginAssemblyPath))
		);
		var gameAssemblyPath = Path.Combine(directory, "Game.dll");
		File.Copy(engineAssemblyPath, gameAssemblyPath);

		try
		{
			var context = new ProjectAssemblyContext([gameAssemblyPath]);
			var log = new List<string>();
			var icons = new EditorIconLibrary();
			var services = Substitute.For<IServiceProvider>();
			services.GetService(typeof(IEditorIconLibrary)).Returns(icons);

			try
			{
				using var session = EditorPluginLoader.Load(
					context,
					[gameAssemblyPath],
					log.Add,
					services
				);

				session.IsCustomized(typeof(Vector2)).Should().BeTrue();
				session.IsCustomized(typeof(Vector3)).Should().BeTrue();
				session.IsCustomized(typeof(Vector4)).Should().BeTrue();
				session.IsCustomized(typeof(IntVector2)).Should().BeTrue();
				session.IsCustomized(typeof(IntVector3)).Should().BeTrue();
				session.IsCustomized(typeof(IntVector4)).Should().BeTrue();
				session.IsCustomized(typeof(Color32)).Should().BeTrue();

				icons.Find(EditorIconKind.Asset, "NGame.Engine.AudioClip")
					.Should()
					.NotBeNull();
				icons.Find(EditorIconKind.Component, BuiltInDiscriminators.Camera)
					.Should()
					.NotBeNull();
				icons.Find(EditorIconKind.File, ".CS").Should().NotBeNull();
				icons
					.GetIconSources()
					.Should()
					.Equal(["NGame.Engine.Editor"]);
				session.FindFilePreviewProvider(".png").Should().NotBeNull();
				session
					.FindAssetDiscriminatorForExtension(".png")
					.Should()
					.Be(BuiltInDiscriminators.Texture);
				session
					.FindAssetDiscriminatorForExtension(".wav")
					.Should()
					.Be("NGame.Engine.AudioClip");
				log.Should().BeEmpty();
			}
			finally
			{
				context.Unload();
			}
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}
}
