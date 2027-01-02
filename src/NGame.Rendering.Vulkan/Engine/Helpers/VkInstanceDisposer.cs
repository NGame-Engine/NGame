using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Engine.Helpers;



public interface IVkInstanceDisposer
{
	void RegisterAppDisposalAction(Action<Vk> action);
}



public sealed class VkInstanceDisposer(Vk vk) : IDisposable, IVkInstanceDisposer
{
	private readonly Stack<Action<Vk>> _actions = [];


	void IVkInstanceDisposer.RegisterAppDisposalAction(Action<Vk> action)
	{
		_actions.Push(action);
	}


	public void Dispose()
	{
		while (_actions.TryPop(out var action))
		{
			action.Invoke(vk);
		}
	}
}

