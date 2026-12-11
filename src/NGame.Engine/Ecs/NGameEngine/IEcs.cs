using NGame.Ecs;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public interface IEcs
{
	IEntityBuilder AddEntity(string name, Guid? prefabId = null);


	void AddNewComponent<TComponent>(Entity entity, TComponent component)
		where TComponent : notnull;


	TComponent? GetOptionalComponent<TComponent>(Entity entity);


	void UpdateExistingComponent<TComponent>(Entity entity, TComponent component)
		where TComponent : notnull;


	bool IsAlive(Entity entity);

	void DestroyEntity(Entity entity);

	void ApplyChanges();


	void Execute<TQuery, TComponent>(ref TQuery query)
		where TQuery : IQuery<TComponent>;


	void Execute<TQuery, TComponent1, TComponent2>(ref TQuery query)
		where TQuery : IQuery<TComponent1, TComponent2>;


	void Execute<TQuery, TComponent1, TComponent2, TComponent3>(ref TQuery query)
		where TQuery : IQuery<TComponent1, TComponent2, TComponent3>;


	void Execute<TQuery, TComponent1, TComponent2, TComponent3, TComponent4>(
		ref TQuery query
	)
		where TQuery : IQuery
		<TComponent1, TComponent2, TComponent3, TComponent4>;


	void Execute<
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
			TComponent5>;


	void Execute<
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
			TComponent6>;


	void Execute<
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
			TComponent7>;


	void Execute<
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
			TComponent8>;


	void Execute<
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
			TComponent9>;
}
