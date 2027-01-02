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
			var logger = new RecordingLogger<EditorPluginLoader>();
			var icons = new EditorIconLibrary();
			var services = Substitute.For<IServiceProvider>();
			services.GetService(typeof(IEditorIconLibrary)).Returns(icons);

			try
			{
				var loader = new EditorPluginLoader(logger);
				using var session = loader.Load(
					context,
					[gameAssemblyPath],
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
				logger.Entries.Should().BeEmpty();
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
