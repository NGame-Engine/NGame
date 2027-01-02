using Silk.NET.Vulkan;

namespace NGame.Rendering.Vulkan.Base;



public static class ResultExtensions
{
	public static void EnsureSuccess(this Result result)
	{
		if (result == Result.Success) return;

		throw new InvalidOperationException(
			$"Unsuccessful Vulkan call, result: {result}"
		);
	}
}

