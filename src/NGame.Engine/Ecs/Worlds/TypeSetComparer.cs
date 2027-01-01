namespace NGame.Ecs.Worlds;



internal interface ITypeSetComparer : IEqualityComparer<Type[]>;



internal sealed class TypeSetComparer : ITypeSetComparer
{
	public bool Equals(Type[]? x, Type[]? y)
	{
		if (ReferenceEquals(x, y)) return true;
		if (x is null || y is null || x.Length != y.Length) return false;

		return
			Enumerable
				.Range(0, x.Length)
				.All(i => x[i] == y[i]);
	}


	public int GetHashCode(Type[] obj) =>
		obj.Aggregate(0, (current, type) =>
			HashCode.Combine(current, type.GetHashCode())
		);
}
