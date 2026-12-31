using AwesomeAssertions;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.SceneHierarchies.Services;
using NGame.Editor.App.Widgets.SceneHierarchies.State;
using NGame.Editor.Core.History;
using NGame.Editor.Core.Projects;
using NSubstitute;

namespace NGame.Editor.App.Tests.Widgets;



public class AddComponentMenuEntryFactoryTests
{
	[Fact]
	public void GroupsComponentsBySlashSeparatedDiscriminator()
	{
		using var project = new TempProject();
		var document = project.CreatePrefab();
		var entityState = new EntityState(document.Entities[0]);

		var types = new ProjectTypes(
			[],
			[
				new ComponentTypeInfo(
					"Collider",
					"NGame/Physics/Collider",
					typeof(TestTransform)
				),
				new ComponentTypeInfo(
					"Body",
					"NGame/Physics/Body",
					typeof(TestTransform)
				),
				new ComponentTypeInfo(
					"Camera",
					"NGame/Engine/Camera",
					typeof(TestTransform)
				),
				new ComponentTypeInfo("Flat", "FlatComponent", typeof(TestTransform)),
			]
		);
		var session = Substitute.For<ISolutionSession>();
		session.Types.Returns(types);
		var sessionProvider = Substitute.For<ISolutionSessionProvider>();
		sessionProvider.Current.Returns(session);

		var sceneState = new SceneState();
		sceneState.Load(document);
		var factory = new AddComponentMenuEntryFactory(
			sessionProvider,
			sceneState,
			new EditorHistory()
		);
		var entries = factory.Create(entityState).ToList();

		entries.Select(x => x.Header).Should().Equal("NGame", "Flat");
		entries[1].Command.Should().NotBeNull();

		var nGame = entries[0];
		nGame
			.Children.Select(x => x.Header)
			.Should()
			.Equal("Physics", "Engine");

		nGame
			.Children[0]
			.Children.Select(x => x.Header)
			.Should()
			.Equal("Collider", "Body");

		var collider = nGame.Children[0].Children[0];
		collider.Children.Should().BeEmpty();
		collider.Command.Should().NotBeNull();

		collider.Command!.Execute(null);

		entityState
			.Entity.Components.Select(x => x.Discriminator)
			.Should()
			.Contain("NGame/Physics/Collider");
	}
}
