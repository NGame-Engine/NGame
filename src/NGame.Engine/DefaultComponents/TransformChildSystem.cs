using System.Numerics;
using NGame.Ecs;
using NGame.Engine;

namespace NGame.DefaultComponents;



public class TransformChildSystem : ISystem<TransformChild>
{
	private readonly IEcs _ecs;
	private readonly List<Node> _rootNodes = [];

	private readonly GetTransforms _getTransforms;
	private readonly SetTransforms _setTransforms;

	private readonly Dictionary<Entity, Transform> _entityTransforms = [];


	public TransformChildSystem(IEcs ecs)
	{
		_ecs = ecs;
		_getTransforms = new GetTransforms(_entityTransforms);
		_setTransforms = new SetTransforms(_entityTransforms);
	}


	private static IEnumerable<Node> Recurse(Node node)
	{
		yield return node;

		foreach (var n in node.Children.SelectMany(Recurse))
		{
			yield return n;
		}
	}


	public void Add(Entity entity, TransformChild component)
	{
		var parentNode =
			_rootNodes
				.SelectMany(Recurse)
				.FirstOrDefault(x => x.Entity == component.Parent);

		if (parentNode == null)
		{
			parentNode = new Node(component.Parent);
			_rootNodes.Add(parentNode);
		}

		var node = _rootNodes.FirstOrDefault(x => x.Entity == entity);

		if (node != null) _rootNodes.Remove(node);
		else node = new Node(entity);

		parentNode.Children.Add(node);

		var transform = _ecs.GetComponent<Transform>(entity);
		_entityTransforms[entity] = transform;
	}


	public void Remove(Entity entity, TransformChild transformChild)
	{
		var parentEntity = transformChild.Parent;
		var parentNode = _rootNodes.First(x => x.Entity == parentEntity);
		parentNode.Children.RemoveAll(x => x.Entity == entity);

		if (parentNode.Children.Count == 0)
		{
			_rootNodes.Remove(parentNode);
		}
	}


	public void Update()
	{
		var getTransforms = _getTransforms;
		_ecs.Execute<GetTransforms, Transform>(ref getTransforms);
		UpdateTransformsRecursively(_rootNodes, Matrix4x4.Identity);
		var setTransforms = _setTransforms;
		_ecs.Execute<SetTransforms, TransformChild, Transform>(ref setTransforms);
	}


	private void UpdateTransformsRecursively(List<Node> nodes, Matrix4x4 parentMatrix)
	{
		foreach (var node in nodes)
		{
			var transform = _entityTransforms[node.Entity];
			transform.Matrix = Matrix4x4.Multiply(transform.Matrix, parentMatrix);
			_entityTransforms[node.Entity] = transform;

			UpdateTransformsRecursively(node.Children, transform.Matrix);
		}
	}



	private class Node(Entity entity)
	{
		public readonly Entity Entity = entity;
		public readonly List<Node> Children = [];
	}



	private class GetTransforms(Dictionary<Entity, Transform> entityTransforms)
		: IQuery<Transform>
	{
		public void Execute(Span<Entity> entities, Span<Transform> component2Span)
		{
			for (int i = 0; i < entities.Length; i++)
			{
				entityTransforms[entities[i]] = component2Span[i];
			}
		}
	}



	private class SetTransforms(Dictionary<Entity, Transform> entityTransforms)
		: IQuery<TransformChild, Transform>
	{
		public void Execute(
			Span<Entity> entities,
			Span<TransformChild> component1Span,
			Span<Transform> component2Span
		)
		{
			for (int i = 0; i < entities.Length; i++)
			{
				component2Span[i] = entityTransforms[entities[i]];
			}
		}
	}
}
