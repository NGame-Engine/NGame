using System.Reflection;

namespace NGame.Rendering.Vulkan;



internal static class VulkanShaderSources
{
	private static readonly Assembly ShaderAssembly = typeof(VulkanShaderSources).Assembly;


	public static byte[] Load(string fileName)
	{
		var resourceName = $"NGame.Rendering.Vulkan.Shaders.{fileName}";
		using var stream = ShaderAssembly.GetManifestResourceStream(resourceName)
			?? throw new InvalidOperationException(
				$"Shader resource '{resourceName}' was not found."
			);
		using var memory = new MemoryStream();
		stream.CopyTo(memory);
		return memory.ToArray();
	}
}
