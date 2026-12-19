using AwesomeAssertions;
using NGame.Ecs.Components;

namespace NGame.Engine.Tests.Ecs.Components;



public class ComponentEventHubTests
{
	[Fact]
	public void NotifyAdded_NoEventSets_NoError()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();

		// Act
		componentEventHub.NotifyAdded(Guid.NewGuid(), typeof(int), 123);


		// Assert
	}


	[Fact]
	public void NotifyAdded_HasEventSet_CallsEventSet()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();

		bool hasBeenCalled = false;
		componentEventHub.For<int>().Added += (_, _) => hasBeenCalled = true;

		// Act
		componentEventHub.NotifyAdded(Guid.NewGuid(), typeof(int), 123);
		componentEventHub.FlushEvents();


		// Assert
		hasBeenCalled.Should().BeTrue();
	}


	[Fact]
	public void NotifyRemoving_NoEventSets_NoError()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();


		// Act
		componentEventHub.NotifyRemoving(Guid.NewGuid(), typeof(int), 123);


		// Assert
	}


	[Fact]
	public void NotifyRemoving_HasEventSet_CallsEventSet()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();

		bool hasBeenCalled = false;
		componentEventHub.For<int>().Removing += (_, _) => hasBeenCalled = true;


		// Act
		componentEventHub.NotifyRemoving(Guid.NewGuid(), typeof(int), 123);
		componentEventHub.FlushEvents();


		// Assert
		hasBeenCalled.Should().BeTrue();
	}
}
