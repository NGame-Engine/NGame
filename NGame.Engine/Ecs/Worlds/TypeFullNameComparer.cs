namespace NGame.Ecs.Worlds;



internal interface ITypeFullNameComparer : IComparer<Type>;



internal sealed class TypeFullNameComparer : ITypeFullNameComparer
{
	public int Compare(Type? x, Type? y) =>
		string.CompareOrdinal(x?.FullName, y?.FullName);
}
