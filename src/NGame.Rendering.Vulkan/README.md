# NGame Vulkan Renderer

Vulkan rendering backend for NGame. The renderer owns modern Vulkan 2D pipelines,
textures and device memory management while the platform supplies the window,
Vulkan surface and target extent through `VulkanGraphicsSession`.

`NGame.Platform.Desktop` prefers this backend when Vulkan is available and falls
back to the shared OpenGL ES renderer otherwise.

Shader sources are compiled with `glslc` when `VULKAN_SDK` is set (or when
`GlslcPath` is passed explicitly). When `glslc` is unavailable, the checked-in
precompiled SPIR-V files under `Shaders/Compiled` are embedded instead.
