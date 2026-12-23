namespace NGame.Ecs.Worlds;



internal class QueryExecutor(World world)
{
	private readonly Dictionary<Type[], CachedQuery> _cachedQueries =
		new(ReferenceEqualityComparer.Instance);


	public void Execute<TQuery, TComponent>(ref TQuery query)
		where TQuery : IQuery<TComponent>
	{
		var chunkLists = GetChunkLists(ComponentTypes<TComponent>.Types);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex = chunkList.Archetype.TypeIndices[typeof(TComponent)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent>(typeIndex)
				);
			}
		}
	}



	private static class ComponentTypes<TComponent1>
	{
		public static readonly Type[] Types = [typeof(TComponent1)];
	}



	public void Execute<TQuery, TComponent1, TComponent2>(ref TQuery query)
		where TQuery : IQuery<TComponent1, TComponent2>
	{
		var chunkLists = GetChunkLists(ComponentTypes<TComponent1, TComponent2>.Types);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2)
				);
			}
		}
	}



	private static class ComponentTypes<TComponent1, TComponent2>
	{
		public static readonly Type[] Types =
			[typeof(TComponent1), typeof(TComponent2)];
	}



	public void Execute<TQuery, TComponent1, TComponent2, TComponent3>(ref TQuery query)
		where TQuery : IQuery<TComponent1, TComponent2, TComponent3>
	{
		var chunkLists =
			GetChunkLists(ComponentTypes<TComponent1, TComponent2, TComponent3>.Types);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			var typeIndex3 = chunkList.Archetype.TypeIndices[typeof(TComponent3)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2),
					chunk.GetSpan<TComponent3>(typeIndex3)
				);
			}
		}
	}



	private static class ComponentTypes<TComponent1, TComponent2, TComponent3>
	{
		public static readonly Type[] Types =
			[typeof(TComponent1), typeof(TComponent2), typeof(TComponent3)];
	}



	public void Execute<TQuery, TComponent1, TComponent2, TComponent3, TComponent4>(
		ref TQuery query
	) where TQuery : IQuery
		<TComponent1, TComponent2, TComponent3, TComponent4>
	{
		var chunkLists =
			GetChunkLists(
				ComponentTypes<TComponent1, TComponent2, TComponent3, TComponent4>.Types);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			var typeIndex3 = chunkList.Archetype.TypeIndices[typeof(TComponent3)];
			var typeIndex4 = chunkList.Archetype.TypeIndices[typeof(TComponent4)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2),
					chunk.GetSpan<TComponent3>(typeIndex3),
					chunk.GetSpan<TComponent4>(typeIndex4)
				);
			}
		}
	}



	private static class
		ComponentTypes<TComponent1, TComponent2, TComponent3, TComponent4>
	{
		public static readonly Type[] Types =
		[
			typeof(TComponent1),
			typeof(TComponent2),
			typeof(TComponent3),
			typeof(TComponent4),
		];
	}



	public void Execute<
		TQuery,
		TComponent1,
		TComponent2,
		TComponent3,
		TComponent4,
		TComponent5>(ref TQuery query)
		where TQuery : IQuery<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5>
	{
		var chunkLists = GetChunkLists(
			ComponentTypes<
				TComponent1,
				TComponent2,
				TComponent3,
				TComponent4,
				TComponent5>.Types
		);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			var typeIndex3 = chunkList.Archetype.TypeIndices[typeof(TComponent3)];
			var typeIndex4 = chunkList.Archetype.TypeIndices[typeof(TComponent4)];
			var typeIndex5 = chunkList.Archetype.TypeIndices[typeof(TComponent5)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2),
					chunk.GetSpan<TComponent3>(typeIndex3),
					chunk.GetSpan<TComponent4>(typeIndex4),
					chunk.GetSpan<TComponent5>(typeIndex5)
				);
			}
		}
	}



	private static class
		ComponentTypes<TComponent1, TComponent2, TComponent3, TComponent4, TComponent5>
	{
		public static readonly Type[] Types =
		[
			typeof(TComponent1),
			typeof(TComponent2),
			typeof(TComponent3),
			typeof(TComponent4),
			typeof(TComponent5),
		];
	}



	public void Execute<
		TQuery,
		TComponent1,
		TComponent2,
		TComponent3,
		TComponent4,
		TComponent5,
		TComponent6>(ref TQuery query)
		where TQuery : IQuery<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6>
	{
		var chunkLists = GetChunkLists(
			ComponentTypes<
				TComponent1,
				TComponent2,
				TComponent3,
				TComponent4,
				TComponent5,
				TComponent6>.Types
		);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			var typeIndex3 = chunkList.Archetype.TypeIndices[typeof(TComponent3)];
			var typeIndex4 = chunkList.Archetype.TypeIndices[typeof(TComponent4)];
			var typeIndex5 = chunkList.Archetype.TypeIndices[typeof(TComponent5)];
			var typeIndex6 = chunkList.Archetype.TypeIndices[typeof(TComponent6)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2),
					chunk.GetSpan<TComponent3>(typeIndex3),
					chunk.GetSpan<TComponent4>(typeIndex4),
					chunk.GetSpan<TComponent5>(typeIndex5),
					chunk.GetSpan<TComponent6>(typeIndex6)
				);
			}
		}
	}



	private static class
		ComponentTypes<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6>
	{
		public static readonly Type[] Types =
		[
			typeof(TComponent1),
			typeof(TComponent2),
			typeof(TComponent3),
			typeof(TComponent4),
			typeof(TComponent5),
			typeof(TComponent6),
		];
	}



	public void Execute<
		TQuery,
		TComponent1,
		TComponent2,
		TComponent3,
		TComponent4,
		TComponent5,
		TComponent6,
		TComponent7>(ref TQuery query)
		where TQuery : IQuery<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6,
			TComponent7>
	{
		var chunkLists = GetChunkLists(
			ComponentTypes<
				TComponent1,
				TComponent2,
				TComponent3,
				TComponent4,
				TComponent5,
				TComponent6,
				TComponent7>.Types
		);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			var typeIndex3 = chunkList.Archetype.TypeIndices[typeof(TComponent3)];
			var typeIndex4 = chunkList.Archetype.TypeIndices[typeof(TComponent4)];
			var typeIndex5 = chunkList.Archetype.TypeIndices[typeof(TComponent5)];
			var typeIndex6 = chunkList.Archetype.TypeIndices[typeof(TComponent6)];
			var typeIndex7 = chunkList.Archetype.TypeIndices[typeof(TComponent7)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2),
					chunk.GetSpan<TComponent3>(typeIndex3),
					chunk.GetSpan<TComponent4>(typeIndex4),
					chunk.GetSpan<TComponent5>(typeIndex5),
					chunk.GetSpan<TComponent6>(typeIndex6),
					chunk.GetSpan<TComponent7>(typeIndex7)
				);
			}
		}
	}



	private static class
		ComponentTypes<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6,
			TComponent7>
	{
		public static readonly Type[] Types =
		[
			typeof(TComponent1),
			typeof(TComponent2),
			typeof(TComponent3),
			typeof(TComponent4),
			typeof(TComponent5),
			typeof(TComponent6),
			typeof(TComponent7),
		];
	}



	public void Execute<
		TQuery,
		TComponent1,
		TComponent2,
		TComponent3,
		TComponent4,
		TComponent5,
		TComponent6,
		TComponent7,
		TComponent8>(ref TQuery query)
		where TQuery : IQuery<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6,
			TComponent7,
			TComponent8>
	{
		var chunkLists = GetChunkLists(
			ComponentTypes<
				TComponent1,
				TComponent2,
				TComponent3,
				TComponent4,
				TComponent5,
				TComponent6,
				TComponent7,
				TComponent8>.Types
		);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			var typeIndex3 = chunkList.Archetype.TypeIndices[typeof(TComponent3)];
			var typeIndex4 = chunkList.Archetype.TypeIndices[typeof(TComponent4)];
			var typeIndex5 = chunkList.Archetype.TypeIndices[typeof(TComponent5)];
			var typeIndex6 = chunkList.Archetype.TypeIndices[typeof(TComponent6)];
			var typeIndex7 = chunkList.Archetype.TypeIndices[typeof(TComponent7)];
			var typeIndex8 = chunkList.Archetype.TypeIndices[typeof(TComponent8)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2),
					chunk.GetSpan<TComponent3>(typeIndex3),
					chunk.GetSpan<TComponent4>(typeIndex4),
					chunk.GetSpan<TComponent5>(typeIndex5),
					chunk.GetSpan<TComponent6>(typeIndex6),
					chunk.GetSpan<TComponent7>(typeIndex7),
					chunk.GetSpan<TComponent8>(typeIndex8)
				);
			}
		}
	}



	private static class
		ComponentTypes<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6,
			TComponent7,
			TComponent8>
	{
		public static readonly Type[] Types =
		[
			typeof(TComponent1),
			typeof(TComponent2),
			typeof(TComponent3),
			typeof(TComponent4),
			typeof(TComponent5),
			typeof(TComponent6),
			typeof(TComponent7),
			typeof(TComponent8),
		];
	}



	public void Execute<
		TQuery,
		TComponent1,
		TComponent2,
		TComponent3,
		TComponent4,
		TComponent5,
		TComponent6,
		TComponent7,
		TComponent8,
		TComponent9>(ref TQuery query)
		where TQuery : IQuery<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6,
			TComponent7,
			TComponent8,
			TComponent9>
	{
		var chunkLists = GetChunkLists(
			ComponentTypes<
				TComponent1,
				TComponent2,
				TComponent3,
				TComponent4,
				TComponent5,
				TComponent6,
				TComponent7,
				TComponent8,
				TComponent9>.Types
		);

		foreach (var chunkList in chunkLists)
		{
			var typeIndex1 = chunkList.Archetype.TypeIndices[typeof(TComponent1)];
			var typeIndex2 = chunkList.Archetype.TypeIndices[typeof(TComponent2)];
			var typeIndex3 = chunkList.Archetype.TypeIndices[typeof(TComponent3)];
			var typeIndex4 = chunkList.Archetype.TypeIndices[typeof(TComponent4)];
			var typeIndex5 = chunkList.Archetype.TypeIndices[typeof(TComponent5)];
			var typeIndex6 = chunkList.Archetype.TypeIndices[typeof(TComponent6)];
			var typeIndex7 = chunkList.Archetype.TypeIndices[typeof(TComponent7)];
			var typeIndex8 = chunkList.Archetype.TypeIndices[typeof(TComponent8)];
			var typeIndex9 = chunkList.Archetype.TypeIndices[typeof(TComponent9)];
			foreach (var chunk in chunkList.ChunkSpan)
			{
				query.Execute(
					chunk.GetKeySpan(),
					chunk.GetSpan<TComponent1>(typeIndex1),
					chunk.GetSpan<TComponent2>(typeIndex2),
					chunk.GetSpan<TComponent3>(typeIndex3),
					chunk.GetSpan<TComponent4>(typeIndex4),
					chunk.GetSpan<TComponent5>(typeIndex5),
					chunk.GetSpan<TComponent6>(typeIndex6),
					chunk.GetSpan<TComponent7>(typeIndex7),
					chunk.GetSpan<TComponent8>(typeIndex8),
					chunk.GetSpan<TComponent9>(typeIndex9)
				);
			}
		}
	}



	private static class
		ComponentTypes<
			TComponent1,
			TComponent2,
			TComponent3,
			TComponent4,
			TComponent5,
			TComponent6,
			TComponent7,
			TComponent8,
			TComponent9>
	{
		public static readonly Type[] Types =
		[
			typeof(TComponent1),
			typeof(TComponent2),
			typeof(TComponent3),
			typeof(TComponent4),
			typeof(TComponent5),
			typeof(TComponent6),
			typeof(TComponent7),
			typeof(TComponent8),
			typeof(TComponent9),
		];
	}



	private List<ChunkList> GetChunkLists(Type[] componentTypes)
	{
		if (!_cachedQueries.TryGetValue(componentTypes, out var cachedQuery))
		{
			cachedQuery = new CachedQuery();
			_cachedQueries.Add(componentTypes, cachedQuery);
		}

		if (cachedQuery.Version == world.ArchetypeVersion) return cachedQuery.ChunkLists;

		cachedQuery.ChunkLists.Clear();
		world.AddFittingChunkLists(componentTypes, cachedQuery.ChunkLists);
		cachedQuery.Version = world.ArchetypeVersion;

		return cachedQuery.ChunkLists;
	}



	private sealed class CachedQuery
	{
		public List<ChunkList> ChunkLists { get; } = [];
		public int Version { get; set; } = -1;
	}
}
