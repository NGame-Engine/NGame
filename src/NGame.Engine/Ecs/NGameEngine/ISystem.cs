using NGame.Ecs;
using NGame.UpdateLoop;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public interface ISystem<in TComponent>
	: IComponentChangeListener<TComponent>, IUpdateable;
