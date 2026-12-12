using System.Numerics;
using NGame.Ecs;
using NGame.Engine;

namespace NGame.DefaultComponents;



public class TransformSystem(IEcs ecs) : ISystem<Transform>
{
	private readonly Dictionary<Guid, Node> _nodesById = [];
	private readonly List<Node> _roots = [];
	private readonly HashSet<Node> _visited = [];
	private bool _anyTransformDirty;
	private bool _treeNeedsRebuild;


	public void Add(Entity entity, Transform component)
	{
		_anyTransformDirty = true;
	}


	public void Remove(Entity entity, Transform component)
	{
		if (!_nodesById.TryGetValue(entity.Id, out var node)) return;

		UnlinkNode(node);
		_nodesById.Remove(entity.Id);
		_treeNeedsRebuild = true;
		_anyTransformDirty = true;
	}


	public void Update()
	{
		var state = new UpdateState();

		var query = new UpdateNodes(_nodesById, state);
		ecs.Execute<UpdateNodes, Transform>(ref query);

		if (!state.AnyDirty && !_anyTransformDirty && !state.TreeNeedsRebuild)
		{
			return;
		}

		if (state.TreeNeedsRebuild || _treeNeedsRebuild)
		{
			BuildTree();
		}

		ComputeWorldMatrices();

		ApplyWorldMatricesToEcs();

		_treeNeedsRebuild = false;
		_anyTransformDirty = false;
	}


	private void UnlinkNode(Node node)
	{
		if (node.Parent is { } parent)
		{
			parent.Children.Remove(node);
			node.Parent = null;
		}
		else
		{
			_roots.Remove(node);
		}
	}


	private void BuildTree()
	{
		_roots.Clear();
		foreach (var node in _nodesById.Values)
		{
			node.Children.Clear();
			node.Parent = null;
		}

		foreach (var node in _nodesById.Values)
		{
			var parent = node.Transform.Parent;
			if (parent is not null &&
			    _nodesById.TryGetValue(parent.Id, out var parentNode))
			{
				node.Parent = parentNode;
				parentNode.Children.Add(node);
			}
			else
			{
				node.Parent = null;
				_roots.Add(node);
			}
		}
	}


	private void ComputeWorldMatrices()
	{
		_visited.Clear();
		foreach (var root in _roots)
		{
			ComputeWorldMatrix(root, Matrix4x4.Identity, false);
		}
	}


	private void ComputeWorldMatrix(
		Node node,
		Matrix4x4 parentWorldMatrix,
		bool parentDirty
	)
	{
		if (!_visited.Add(node))
		{
			throw new InvalidOperationException(
				$"Circular transform parents for Entity {node.Entity.Id}");
		}

		if (node.IsDirty || parentDirty)
		{
			node.Transform.WorldMatrix = node.Transform.LocalMatrix * parentWorldMatrix;
			node.IsDirty = false;
			parentDirty = true;
		}

		foreach (var child in node.Children)
		{
			ComputeWorldMatrix(child, node.Transform.WorldMatrix, parentDirty);
		}

		_visited.Remove(node);
	}


	private void ApplyWorldMatricesToEcs()
	{
		var query = new ApplyWorldMatrices(_nodesById);
		ecs.Execute<ApplyWorldMatrices, Transform>(ref query);
	}



	private sealed class Node
	{
		public Entity Entity = null!;
		public Transform Transform;
		public Node? Parent;
		public readonly List<Node> Children = [];
		public bool IsDirty;
	}



	private sealed class UpdateState
	{
		public bool AnyDirty;
		public bool TreeNeedsRebuild;
	}



	private readonly struct UpdateNodes(
		Dictionary<Guid, Node> nodesById,
		UpdateState state
	) : IQuery<Transform>
	{
		public void Execute(Span<Entity> entities, Span<Transform> transforms)
		{
			for (var i = 0; i < entities.Length; i++)
			{
				var entity = entities[i];
				var transform = transforms[i];

				if (nodesById.TryGetValue(entity.Id, out var node))
				{
					if (transform.ParentChanged)
					{
						state.TreeNeedsRebuild = true;
					}

					if (transform.TransformChanged)
					{
						node.Transform = transform;
						node.IsDirty = true;
						state.AnyDirty = true;
					}
				}
				else
				{
					node = new Node
					{
						Entity = entity,
						Transform = transform,
						IsDirty = true,
					};
					nodesById[entity.Id] = node;
					state.TreeNeedsRebuild = true;
					state.AnyDirty = true;
				}
			}
		}
	}



	private readonly struct ApplyWorldMatrices(Dictionary<Guid, Node> nodesById)
		: IQuery<Transform>
	{
		public void Execute(Span<Entity> entities, Span<Transform> transforms)
		{
			for (var i = 0; i < entities.Length; i++)
			{
				var entity = entities[i];
				var node = nodesById[entity.Id];
				var transform = node.Transform;
				transform.ParentChanged = false;
				transforms[i] = transform;
			}
		}
	}
}
