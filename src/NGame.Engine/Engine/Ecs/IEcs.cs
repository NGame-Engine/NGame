using NGame.Ecs;

namespace NGame.Engine;



public interface IEcs
{
	IEntityBuilder AddEntity(string name);


	void AddNewComponent<TComponent>(Guid entityId, TComponent component)
		where TComponent : notnull;


	TComponent? GetOptionalComponent<TComponent>(Guid entityId);


	/// <summary>True when the entity currently has a component of that type.</summary>
	bool HasComponent<TComponent>(Guid entityId);


	void UpdateExistingComponent<TComponent>(Guid entityId, TComponent component)
		where TComponent : notnull;


	bool IsAlive(Guid entityId);

	void DestroyEntity(Guid entityId);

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
