namespace NGame.Ecs.Worlds;



internal interface ITypeSetComparer : IEqualityComparer<Type[]>;



internal sealed class TypeSetComparer : ITypeSetComparer
{
	public bool Equals(Type[]? x, Type[]? y)
	{
		if (ReferenceEquals(x, y)) return true;
		if (x is null || y is null || x.Length != y.Length) return false;

		for (var i = 0; i < x.Length; i++)
		{
			if (x[i] != y[i]) return false;
		}

		return true;
	}


	public int GetHashCode(Type[] obj)
	{
		var hash = 0;
		foreach (var type in obj)
		{
			hash = HashCode.Combine(hash, type.GetHashCode());
		}

		return hash;
	}
}
