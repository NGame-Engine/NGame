using NGame.Ecs;
using NGame.UpdateLoop;

namespace NGame.Engine;



public interface ISystem<in TComponent>
	: IComponentChangeListener<TComponent>, IUpdateable;
