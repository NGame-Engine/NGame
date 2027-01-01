using AwesomeAssertions;
using NGame.Ecs;
using NSubstitute;

namespace NGame.Engine.Tests.Ecs.NGameEngine;



public class ComponentWrapperTests
{
	[Fact]
	public void EntityId_ReturnsConstructorEntityId()
	{
		// Arrange
		var ecs = Substitute.For<IEcs>();
		var entity = Guid.NewGuid();
		var wrapper = new ComponentWrapper<TestComponent>(ecs, entity);

		// Act
		var result = wrapper.EntityId;

		// Assert
		result.Should().Be(entity);
	}


	[Fact]
	public void Get_ReturnsComponentFromEcs()
	{
		// Arrange
		var ecs = Substitute.For<IEcs>();
		var entity = Guid.NewGuid();
		var expectedComponent = new TestComponent { Value = 42 };

		ecs.GetOptionalComponent<TestComponent>(entity).Returns(expectedComponent);

		var wrapper = new ComponentWrapper<TestComponent>(ecs, entity);

		// Act
		var result = wrapper.Get();

		// Assert
		result.Should().Be(expectedComponent);
		ecs.Received(1).GetOptionalComponent<TestComponent>(entity);
	}


	[Fact]
	public void Edit_InvokesUpdateAndUpdatesExistingComponentInEcs()
	{
		// Arrange
		var ecs = Substitute.For<IEcs>();
		var entity = Guid.NewGuid();
		var initialComponent = new TestComponent { Value = 10 };

		ecs.GetOptionalComponent<TestComponent>(entity).Returns(initialComponent);

		var wrapper = new ComponentWrapper<TestComponent>(ecs, entity);

		// Act
		wrapper.Edit((ref component) => component.Value = 99);

		// Assert
		ecs.Received(1).UpdateExistingComponent(entity, new TestComponent { Value = 99 });
	}



	private struct TestComponent
	{
		public int Value { get; set; }
	}
}
