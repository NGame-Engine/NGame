using AwesomeAssertions;
using NGame.Ecs.Components;

namespace NGame.Engine.Tests.Ecs.Components;



public class ComponentEventHubTests
{
	[Fact]
	public void InvokeAdded_NoEventSets_NoError()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();

		// Act
		componentEventHub.InvokeAdded(new Entity(), typeof(int), 123);


		// Assert
	}


	[Fact]
	public void InvokeAdded_HasEventSet_CallsEventSet()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();

		bool hasBeenCalled = false;
		componentEventHub.For<int>().Added += (_, _) => hasBeenCalled = true;

		// Act
		componentEventHub.InvokeAdded(new Entity(), typeof(int), 123);


		// Assert
		hasBeenCalled.Should().BeTrue();
	}


	[Fact]
	public void InvokeRemoving_NoEventSets_NoError()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();


		// Act
		componentEventHub.InvokeRemoving(new Entity(), typeof(int), 123);


		// Assert
	}


	[Fact]
	public void InvokeRemoving_HasEventSet_CallsEventSet()
	{
		// Arrange
		var componentEventHub = new ComponentEventHub();

		bool hasBeenCalled = false;
		componentEventHub.For<int>().Removing += (_, _) => hasBeenCalled = true;


		// Act
		componentEventHub.InvokeRemoving(new Entity(), typeof(int), 123);


		// Assert
		hasBeenCalled.Should().BeTrue();
	}
}
