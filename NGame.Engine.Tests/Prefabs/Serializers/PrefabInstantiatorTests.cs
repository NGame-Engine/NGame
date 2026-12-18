using System.Numerics;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using NGame.Ecs;
using NGame.Engine;
using NGame.Prefabs.Serializers;
using NSubstitute;

namespace NGame.Engine.Tests.Prefabs.Serializers;



public class PrefabInstantiatorTests
{
	[Fact]
	public async Task Instantiate_PrefabInCache_UsesCachedNode()
	{
		// Arrange
		var prefabCache = Substitute.For<IPrefabCache>();
		var prefabJsonProvider = Substitute.For<IPrefabJsonProvider>();
		var prefabSerializer = Substitute.For<IPrefabSerializer>();
		var ecs = Substitute.For<IEcs>();

		var prefabLoader = new PrefabInstantiator(
			prefabCache,
			prefabJsonProvider,
			prefabSerializer,
			ecs
		);

		var prefabId = Guid.NewGuid();
		var cachedJsonNode = JsonNode.Parse("{\"Name\": \"Test\"}")!;
		var prefab = new Prefab
		{
			Id = prefabId,
			Name = "CachedPrefab",
			Components = [42, "comp"]
		};
		var expectedEntity = Guid.NewGuid();

		prefabCache.HasPrefab(prefabId).Returns(true);
		prefabCache.GetPrefab(prefabId).Returns(cachedJsonNode);
		prefabSerializer.Deserialize(cachedJsonNode).Returns(prefab);

		var entityBuilder = Substitute.For<IEntityBuilder>();
		entityBuilder.EntityId.Returns(expectedEntity);
		entityBuilder.WithComponents(prefab.Components).Returns(entityBuilder);
		ecs.AddEntity(prefab.Name).Returns(entityBuilder);

		// Act
		var loadedPrefab = await prefabLoader.LoadAsync(prefabId);
		var result = prefabLoader.Instantiate(loadedPrefab);

		// Assert
		result.Should().Be(expectedEntity);
		prefabCache.Received(1).GetPrefab(prefabId);
		_ = prefabJsonProvider.DidNotReceiveWithAnyArgs().GetMergedNode(default);
		prefabCache.DidNotReceiveWithAnyArgs().AddPrefab(default, null!);
		prefabSerializer.Received(1).Deserialize(cachedJsonNode);
		ecs.Received(1).AddEntity(prefab.Name);
		entityBuilder.Received(1).WithComponents(prefab.Components);
	}


	[Fact]
	public async Task Instantiate_PrefabNotInCache_LoadsMergedNodeAndAddsToCache()
	{
		// Arrange
		var prefabCache = Substitute.For<IPrefabCache>();
		var prefabJsonProvider = Substitute.For<IPrefabJsonProvider>();
		var prefabSerializer = Substitute.For<IPrefabSerializer>();
		var ecs = Substitute.For<IEcs>();

		var prefabLoader = new PrefabInstantiator(
			prefabCache,
			prefabJsonProvider,
			prefabSerializer,
			ecs
		);

		var prefabId = Guid.NewGuid();
		var mergedJsonNode = JsonNode.Parse("{\"Name\": \"Merged\"}")!;
		var prefab = new Prefab
		{
			Id = prefabId,
			Name = "MergedPrefab",
			Components = ["test"]
		};
		var expectedEntity = Guid.NewGuid();

		prefabCache.HasPrefab(prefabId).Returns(false);
		prefabJsonProvider.GetMergedNode(prefabId).Returns(mergedJsonNode);
		prefabSerializer.Deserialize(mergedJsonNode).Returns(prefab);

		var entityBuilder = Substitute.For<IEntityBuilder>();
		entityBuilder.EntityId.Returns(expectedEntity);
		entityBuilder.WithComponents(prefab.Components).Returns(entityBuilder);
		ecs.AddEntity(prefab.Name).Returns(entityBuilder);

		// Act
		var loadedPrefab = await prefabLoader.LoadAsync(prefabId);
		var result = prefabLoader.Instantiate(loadedPrefab);

		// Assert
		result.Should().Be(expectedEntity);
		_ = prefabJsonProvider.Received(1).GetMergedNode(prefabId);
		prefabCache.Received(1).AddPrefab(prefabId, mergedJsonNode);
		prefabCache.DidNotReceive().GetPrefab(prefabId);
		prefabSerializer.Received(1).Deserialize(mergedJsonNode);
		ecs.Received(1).AddEntity(prefab.Name);
		entityBuilder.Received(1).WithComponents(prefab.Components);
	}


	[Fact]
	public async Task Instantiate_PrefabWithNestedChildren_InstantiatesAllRecursivelyAndReturnsRootEntity()
	{
		// Arrange
		var prefabCache = Substitute.For<IPrefabCache>();
		var prefabJsonProvider = Substitute.For<IPrefabJsonProvider>();
		var prefabSerializer = Substitute.For<IPrefabSerializer>();
		var ecs = Substitute.For<IEcs>();

		var prefabLoader = new PrefabInstantiator(
			prefabCache,
			prefabJsonProvider,
			prefabSerializer,
			ecs
		);

		var rootId = Guid.NewGuid();
		var child1Id = Guid.NewGuid();
		var child2Id = Guid.NewGuid();
		var grandChildId = Guid.NewGuid();

		var grandChild = new Prefab
		{
			Id = grandChildId,
			Name = "GrandChild",
			Components = ["grandChildComp"]
		};
		var child1 = new Prefab
		{
			Id = child1Id,
			Name = "Child1",
			Components = ["child1Comp"],
			Children = [grandChild]
		};
		var child2 = new Prefab
		{
			Id = child2Id,
			Name = "Child2",
			Components = ["child2Comp"]
		};
		var rootPrefab = new Prefab
		{
			Id = rootId,
			Name = "Root",
			Components = ["rootComp"],
			Children = [child1, child2]
		};

		var rootEntity = Guid.NewGuid();
		var child1Entity = Guid.NewGuid();
		var child2Entity = Guid.NewGuid();
		var grandChildEntity = Guid.NewGuid();

		var jsonNode = JsonNode.Parse("{}")!;
		prefabCache.HasPrefab(rootId).Returns(true);
		prefabCache.GetPrefab(rootId).Returns(jsonNode);
		prefabSerializer.Deserialize(jsonNode).Returns(rootPrefab);

		var rootBuilder = Substitute.For<IEntityBuilder>();
		rootBuilder.EntityId.Returns(rootEntity);
		rootBuilder.WithComponents(rootPrefab.Components).Returns(rootBuilder);
		ecs.AddEntity(rootPrefab.Name).Returns(rootBuilder);

		var child1Builder = Substitute.For<IEntityBuilder>();
		child1Builder.EntityId.Returns(child1Entity);
		child1Builder.WithComponents(child1.Components).Returns(child1Builder);
		ecs.AddEntity(child1.Name).Returns(child1Builder);

		var child2Builder = Substitute.For<IEntityBuilder>();
		child2Builder.EntityId.Returns(child2Entity);
		child2Builder.WithComponents(child2.Components).Returns(child2Builder);
		ecs.AddEntity(child2.Name).Returns(child2Builder);

		var grandChildBuilder = Substitute.For<IEntityBuilder>();
		grandChildBuilder.EntityId.Returns(grandChildEntity);
		grandChildBuilder.WithComponents(grandChild.Components).Returns(grandChildBuilder);
		ecs.AddEntity(grandChild.Name).Returns(grandChildBuilder);

		// Act
		var loadedPrefab = await prefabLoader.LoadAsync(rootId);
		var result = prefabLoader.Instantiate(loadedPrefab);

		// Assert
		result.Should().Be(rootEntity);

		ecs.Received(1).AddEntity(rootPrefab.Name);
		rootBuilder.Received(1).WithComponents(rootPrefab.Components);

		ecs.Received(1).AddEntity(child1.Name);
		child1Builder.Received(1).WithComponents(child1.Components);

		ecs.Received(1).AddEntity(child2.Name);
		child2Builder.Received(1).WithComponents(child2.Components);

		ecs.Received(1).AddEntity(grandChild.Name);
		grandChildBuilder.Received(1).WithComponents(grandChild.Components);
	}


	[Fact]
	public void Instantiate_PrefabWithChildren_AssignsChildTransformParent()
	{
		// Arrange
		var ecs = Substitute.For<IEcs>();

		var instantiator = new PrefabInstantiator(
			Substitute.For<IPrefabCache>(),
			Substitute.For<IPrefabJsonProvider>(),
			Substitute.For<IPrefabSerializer>(),
			ecs
		);

		var grandChildPrefab = new Prefab
		{
			Name = "GrandChild",
			Components = [new Transform { Position = Vector3.UnitY }]
		};

		var childPrefab = new Prefab
		{
			Name = "Child",
			Components = [new Transform { Position = Vector3.UnitX }],
			Children = [grandChildPrefab]
		};

		var rootPrefab = new Prefab
		{
			Name = "Root",
			Components = [new Transform()],
			Children = [childPrefab]
		};

		var rootEntityId = Guid.NewGuid();
		var childEntityId = Guid.NewGuid();
		var grandChildEntityId = Guid.NewGuid();

		var rootBuilder = Substitute.For<IEntityBuilder>();
		rootBuilder.EntityId.Returns(rootEntityId);
		rootBuilder.WithComponents(rootPrefab.Components).Returns(rootBuilder);
		ecs.AddEntity(rootPrefab.Name).Returns(rootBuilder);

		var childBuilder = Substitute.For<IEntityBuilder>();
		childBuilder.EntityId.Returns(childEntityId);
		childBuilder.WithComponents(childPrefab.Components).Returns(childBuilder);
		ecs.AddEntity(childPrefab.Name).Returns(childBuilder);

		var grandChildBuilder = Substitute.For<IEntityBuilder>();
		grandChildBuilder.EntityId.Returns(grandChildEntityId);
		grandChildBuilder.WithComponents(grandChildPrefab.Components)
			.Returns(grandChildBuilder);
		ecs.AddEntity(grandChildPrefab.Name).Returns(grandChildBuilder);

		// Act
		var result = instantiator.Instantiate(rootPrefab);

		// Assert
		result.Should().Be(rootEntityId);

		ecs.Received(1).UpdateExistingComponent(
			childEntityId,
			Arg.Is<Transform>(x => x.ParentId == rootEntityId)
		);

		ecs.Received(1).UpdateExistingComponent(
			grandChildEntityId,
			Arg.Is<Transform>(x => x.ParentId == childEntityId)
		);

		ecs.DidNotReceive().UpdateExistingComponent(
			rootEntityId,
			Arg.Any<Transform>()
		);
	}
}
