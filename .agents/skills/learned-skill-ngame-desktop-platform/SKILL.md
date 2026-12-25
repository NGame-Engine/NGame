---
name: ngame-desktop-platform
description: Extend the NGame desktop platform with GL systems, embedded shaders, window/view wiring and Silk.NET input while keeping resource lifetime and AOT registration correct.
source: learned
---

# NGame Desktop Platform

## When to Use

Use this skill when working in `src/NGame.Platform.Desktop/` or when adding desktop-only behavior to a game:

- Adding a render pass, GPU-backed system, shader, or texture/font/tilemap feature.
- Wiring Silk.NET window events, resize/close cleanup, or the update/render loop.
- Adding or changing keyboard, mouse, joystick, pointer, or text input.
- Adding desktop engine components that need JSON registration and AOT support.
- Configuring the window through `WindowSettings`.

## Procedure

1. Decide which installer owns the feature:
   - Graphics and window: `AddOpenGl2D()` for services, `UseOpenGl2D()` for runtime wiring.
   - Input: `AddDesktopInput()` for services, `UseDesktopInput()` to force creation.
   - Keep the platform entry point thin: `AddNGameDesktopPlatform()` chains the two `Add...` methods, `RunDesktopPlatform()` resolves `IView` and calls `view.Run()`.

2. Create every object that touches OpenGL through `IFactory<T>` (`builder.Services.AddFactory<TService, TFactory>()`). The GL context only exists after the `IView` is created, so constructors must not call GL; the factory's `Create()` runs after the view service exists. Register free-standing state (registries, buffers, shader APIs) as singletons.

3. Implement a new render system as a component listener plus a draw method:
   - Type: `IComponentChangeListener<TComponent>` with `Add(entityId, component)` / `Remove(entityId, component)` maintaining a `Dictionary<Guid, ...>` material/cache.
   - Draw: call `ecs.Execute<YourQuery, T1, T2>(ref query)` with a nested `IQuery<...>`; iterate the `Span`s, cull against the camera AABB, then emit GPU data.
   - Batch: sort sprites by depth descending, then texture id, then insertion index (`SpriteSorter` is the model), and issue one instanced draw per texture batch.
   - Handle buffer growth: if capacity changed, re-upload the whole vertex buffer with the new array size before updating data.

4. Register the system so events actually flow:
   - `app.UseComponentListener<TListener, TComponent>()` to subscribe `Add`/`Remove`.
   - Add cleanup with `BeforeViewDestroyed<TService>(action)` for every GL object (VAO, program, buffers, textures, render targets).
   - Put the system's `Draw()` in `RenderSystem.Draw()` in pipeline order: clear screen → update camera → tilemaps → sprites → GUI → text.

5. Ship shaders as embedded resources:
   - The csproj already embeds `**/*.frag;**/*.vert`; add a `static readonly Resource` next to related resources (see `Graphics/Common/Resources.cs`).
   - `Resource` resolves `${locatorType.Namespace}.${fileName}` from the executing assembly, so the file's folder namespace must equal the locator type's namespace. Read with `GetUtf8String()` and compile via `ShaderApi.CompileShader(vertex, fragment)`.
   - Cache uniform locations at compile time (see `QuadShaderFactory`), not per frame.

6. Bind the view lifecycle once in `UseOpenGl2D()` via `ViewEventConnector`:
   - `Resize` → `LowLevelCalls.SetViewPort` and `CameraUpdater.SetScreenSize`.
   - `Update` → `updateTimer.RunUpdates()`; `Render` → `renderSystem.Draw()`.
   - `FocusChanged` → resume/deactivate the in-game lifecycle; `Closing` → destroy.
   - Do not subscribe these events a second time elsewhere.

7. Add desktop components with serialization + AOT support:
   - Annotate with `[Component(Discriminator = ...)]`, keep runtime state in `[JsonIgnore]` members.
   - Declare each component in `GraphicsComponentContext` with `[JsonSerializable]`.
   - Call `builder.AddJsonContext(GraphicsComponentContext.Default)` in `AddOpenGl2D()` and `app.UseAOTNGameTypesInThisAssembly()` in `UseOpenGl2D()`.

8. Wire input through the registry, not directly into game code:
   - `InputContextWrapper` exists so DI never disposes Silk.NET's `IInputContext`; keep a single instance.
   - `DesktopInputSource` adds devices with `registry.AddDevice`, maps Silk enums via `KeyMapper`/`MouseButtonMapper`, and updates `SetButton`/`SetAxis`/`SetPointer`.
   - Update surface size on `FramebufferResize`; combine surrogate char pairs before `CommitText`.
   - For joysticks, store handler delegates so disconnect can unsubscribe and dispose the device token.

9. Configure the window through the options pattern: `WindowSettings` binds `NGame.Platform.Desktop:Window`; `ViewFactory` applies `Title`/`StartSize` and the OpenGL ES 3.1 forward-compatible context. Do not hard-code window values in `ViewFactory`.

10. Verify:
   - Build the platform and solution; run `NGame.Platform.Desktop.Tests`.
   - Run `dotnet format --exclude-diagnostics IL2026 IL3050`.
   - Exercise the change through `NGame.Platform.Desktop.Demo` (it calls `AddNGameDesktopPlatform()` then `UseDesktopInput()`, `UseNGame()`, `UseOpenGl2D()`, `UseAOTNGameTypesInThisAssembly()`).

## Pitfalls

- Calling GL or `view.CreateOpenGL()` from a constructor or eager singleton instead of an `IFactory<T>`; the context does not exist yet.
- Forgetting `BeforeViewDestroyed(...)` cleanup, leaking VAOs/programs/buffers/textures across window recreation.
- A shader `Resource` whose `locatorType.Namespace` does not match the `.frag`/`.vert` folder, producing a null manifest stream (`NullReferenceException` in `OpenStream`).
- Re-querying uniform locations every frame instead of caching them at compile.
- Registering a component listener after entities already exist, so their `Add` events were missed; register during `UseOpenGl2D()` before the scene spawns.
- Adding a `[JsonSerializable]` component but forgetting `AddJsonContext` or `UseAOTNGameTypesInThisAssembly()`, so it fails to deserialize or is trimmed.
- Letting DI dispose the `IInputContext`, or losing joystick handlers so disconnect cannot unsubscribe (leak plus callbacks after removal).
- Applying the camera Z-flip twice or skipping `CameraUpdater`'s `X-right, Y-up, Z-forward` convention, flipping the scene.
- Growing a GPU batch without resizing the backing `GlVertexBuffer`, so draws read stale/unallocated data.
- Adding a new `Draw()` call outside `RenderSystem` order, or after GUI/text, causing incorrect layering.
- Introducing runtime reflection or trimming-unsafe code in the platform; it is `IsTrimmable` and ships inside games, unlike the editor tooling.