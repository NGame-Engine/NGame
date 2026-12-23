using AwesomeAssertions;
using NGame.Ecs;
using NGame.Ecs.Components;
using NGame.Ecs.Worlds;

namespace NGame.Engine.Tests.Ecs.Worlds;



public class QueryExecutorTests
{
	private static World CreateWorld() =>
		new(
			new ComponentEventHub(),
			new TypeSetComparer(),
			new TypeFullNameComparer(),
			new ComponentTypeRegistry()
		);


	[Fact]
	public void Execute_ShouldIncludeEntitiesAddedToExistingArchetype()
	{
		// Arrange
		var world = CreateWorld();
		var queryExecutor = new QueryExecutor(world);

		var entity1 = Guid.NewGuid();
		world.AddNewEntity(entity1, CreateComponents<int>());

		var query1 = new CollectIntQuery();
		queryExecutor.Execute<CollectIntQuery, int>(ref query1);

		var entity2 = Guid.NewGuid();
		world.AddNewEntity(entity2, CreateComponents<int>());

		// Act
		var query2 = new CollectIntQuery();
		queryExecutor.Execute<CollectIntQuery, int>(ref query2);

		// Assert
		query1.Entities.Should().Contain(entity1);
		query2.Entities.Should().Contain(entity1);
		query2.Entities.Should().Contain(entity2);
	}


	[Fact]
	public void Execute_ShouldIncludeEntitiesFromArchetypeCreatedAfterExecution()
	{
		// Arrange
		var world = CreateWorld();
		var queryExecutor = new QueryExecutor(world);

		var entity1 = Guid.NewGuid();
		world.AddNewEntity(entity1, CreateComponents<int>());

		var query1 = new CollectIntQuery();
		queryExecutor.Execute<CollectIntQuery, int>(ref query1);

		var entity2 = Guid.NewGuid();
		world.AddNewEntity(entity2, CreateComponents<int, string>());

		// Act
		var query2 = new CollectIntQuery();
		queryExecutor.Execute<CollectIntQuery, int>(ref query2);

		// Assert
		query1.Entities.Should().Contain(entity1);
		query2.Entities.Should().Contain(entity2);
	}


	[Fact]
	public void Execute_ShouldExcludeEntitiesOfArchetypeRemovedAfterExecution()
	{
		// Arrange
		var world = CreateWorld();
		var queryExecutor = new QueryExecutor(world);

		var entity1 = Guid.NewGuid();
		world.AddNewEntity(entity1, CreateComponents<int>());

		var entity2 = Guid.NewGuid();
		world.AddNewEntity(entity2, CreateComponents<int, string>());

		var query1 = new CollectIntQuery();
		queryExecutor.Execute<CollectIntQuery, int>(ref query1);

		// Act
		world.DestroyEntity(entity2);

		var query2 = new CollectIntQuery();
		queryExecutor.Execute<CollectIntQuery, int>(ref query2);

		// Assert
		query1.Entities.Should().Contain(entity2);
		query2.Entities.Should().NotContain(entity2);
		query2.Entities.Should().Contain(entity1);
	}


	private static Dictionary<Type, object> CreateComponents<T1>() =>
		new() { { typeof(T1), 0 } };

	private static Dictionary<Type, object> CreateComponents<T1, T2>() => new()
	{
		{ typeof(T1), 0 },
		{ typeof(T2), "" },
	};


	private sealed class CollectIntQuery : IQuery<int>
	{
		public List<Guid> Entities { get; } = [];


		public void Execute(Span<Guid> entityIds, Span<int> componentSpan)
		{
			Entities.AddRange(entityIds.ToArray());
		}
	}
}
