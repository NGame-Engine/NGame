using AwesomeAssertions;
using NGame.Ecs.Components;

namespace NGame.Engine.Tests.Ecs.Components;



public class ComponentEventSetTests
{
	[Fact]
	public void InvokeAdded_NoDelegate_Succeeds()
	{
		// Arrange
		var eventSet = new ComponentEventSet<int>();

		// Act
		eventSet.InvokeAdded(Guid.NewGuid(), 123);


		// Assert
	}


	[Fact]
	public void InvokeAdded_Delegate_IsCalled()
	{
		// Arrange
		var eventSet = new ComponentEventSet<int>();
		var addedHasBeenCalled = false;
		eventSet.Added += (_, _) => addedHasBeenCalled = true;

		// Act
		eventSet.InvokeAdded(Guid.NewGuid(), 123);


		// Assert
		addedHasBeenCalled.Should().BeTrue();
	}


	[Fact]
	public void InvokeRemoving_NoDelegate_Succeeds()
	{
		// Arrange
		var eventSet = new ComponentEventSet<int>();

		// Act
		eventSet.InvokeRemoving(Guid.NewGuid(), 123);


		// Assert
	}


	[Fact]
	public void InvokeRemoving_Delegate_IsCalled()
	{
		// Arrange
		var eventSet = new ComponentEventSet<int>();
		var removingHasBeenCalled = false;
		eventSet.Removing += (_, _) => removingHasBeenCalled = true;

		// Act
		eventSet.InvokeRemoving(Guid.NewGuid(), 123);


		// Assert
		removingHasBeenCalled.Should().BeTrue();
	}
}
