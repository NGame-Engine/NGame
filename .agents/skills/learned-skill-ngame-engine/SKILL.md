---
name: ngame-engine-development
description: Add or change NGame.Engine assets, components, scripts, systems and installers while keeping registration, ECS timing and AOT rules intact.
source: learned
---

# NGame Engine Development

## When to Use

Use this skill when working inside `src/NGame.Engine` or when a game consumes it, specifically when you:

- Define a new asset, component, script, system, or installer.
- Wire `AddNGame()` / `UseNGame()` or platform startup.
- Add or debug ECS queries, entity creation, or frame-time component changes.
- Make a type survive trimming / native AOT.
- Pick between reflection registration and source-generated registration.

## Procedure

1. Identify the type category before writing code, because each has its own base type and registration path:
   - Asset: derive from `Asset` in `NGame.Contracts`, register with `UseAsset<T>()` / `UseAssetSerializers(...)`.
   - Component: annotate a `struct` or `class` with `[Component(Discriminator = ...)]`, register with `UseComponent<T>()` / `UseComponentSerializers(...)`.
   - Script: derive from `Script`, annotate with `[Component(...)]`, register with `UseScripts<T>()`, which also installs `IScriptSystem<TScript>` so `OnUpdate` runs.
   - System: implement `ISystem<TComponent>` (which is `IComponentChangeListener<TComponent>` + `IUpdateable`), install with `UseSystem<TSystem, TComponent>()`.

2. Define components and assets as serializable shapes:
   - Components are stored in chunks, so keep them `struct` where practical and give them a parameterless shape (primary constructor with defaults, like `SpriteRenderer()`).
   - Use `[JsonIgnore]` on runtime-only members (caches, wrappers, computed matrices).
   - Give every discriminatable type an explicit discriminator (a convention constant in `NGame.Contracts` or `[Component(Discriminator = "...")]`); the discriminator is the persisted contract, so treat renames as breaking.

3. Register types through exactly one layer:
   - Easy layer (reflection, warned for trimming/AOT): `app.UseNGameTypesInThisAssembly()` scans the entry assembly, or `UseNGameTypesInThisAssembly(assembly)` for an explicit one. Single types: `UseAsset<T>()`, `UseComponent<T>()`, `UseScripts<T>()`.
   - Performance layer (AOT-safe): declare types in a `JsonSerializerContext` with `[JsonSerializable(typeof(...))]`, add it with `builder.AddNGame().AddJsonContext(GameJsonContext.Default)`, then call the generated `UseAOTNGameTypesInThisAssembly()` after `UseNGame()`. Plugins expose that call from their own `Use...` method.
   - Never register the same type twice (including across both layers); registration throws.

4. Wire the host in the documented order:
   - Build phase: `builder.AddNGame()` (chains lifecycle, assets, default components, ECS, inputs, parallelism, prefabs, scripts, update loop) plus platform `Add...` calls and `AddJsonContext`.
   - Runtime phase: `app.UseNGame()` after `Use...` input/platform calls, then `UseAOTNGameTypesInThisAssembly()`.
   - `UseNGame()` calls `UseEcs()` before `UseDefaultComponents()` so `TransformSystem` runs after `FrameChangeApplier`; do not reorder without accounting for the one-frame `WorldMatrix == Matrix4x4.Identity` bug.

5. Respect deferred ECS changes:
   - `IEcs.AddEntity(name)` returns `IEntityBuilder`; add components with `WithComponent` / `WithComponents`.
   - Structural mutations (`AddNewComponent`, `UpdateExistingComponent`, `DestroyEntity`) go into a `ChangeBuffer`/`ChangeSet` and are applied when `FrameChangeApplier` runs. `IsAlive` accounts for pending new entities; `GetOptionalComponent` sees pending values.
   - Do not assume a just-created entity is already in a chunk in the same frame.

6. Author queries for the performance path:
   - Implement `IQuery<T1..T9>` and call `ecs.Execute<TQuery, T1..T9>(ref query)`.
   - Queries receive `Span<Guid>` plus component spans per chunk; iterate the spans, do not allocate per entity.
   - Cheaper authoring path is `Script` with `Components.GetWrapped<T>()`/`Get<T>()`; prefer raw queries and systems for hot paths.

7. Use lifecycle hooks correctly:
   - `Script.OnEnable` / `OnDisable` / `OnUpdate`; get the `IComponentWrapper<Transform>` in `OnEnable`, not in the constructor.
   - Script helpers (`Entity`, `Input`, `Time`, `Async`, `Components`, `Entities`, `Ecs`, `Log`) come from `Plugin` and are only valid after the script is installed.
   - Long-running work uses `StartAsync(...)`, which flows through `IAsyncScheduler`.

8. Keep the engine AOT-compatible:
   - Engine code may not rely on runtime reflection for registration; `NGame.Engine` is `IsAotCompatible`.
   - Any new `[RequiresUnreferencedCode]` / `[RequiresDynamicCode]` helper belongs to the easy layer and must be mirrored by source-generated emission in `NGame.Engine.SourceGeneration`.
   - Do not add reflective code paths that the generator cannot replace; add the generated counterpart for every descriptor kind.

9. Verify:
   - Build and test the solution (`dotnet build NGame.slnx`, `dotnet test`).
   - Run `dotnet format --exclude-diagnostics IL2026 IL3050` after edits.
   - For behavior that touches registration or ECS timing, exercise it through the demo project rather than assuming.

## Pitfalls

- Registering a type twice, or registering a `Script` only as a component: the script gets no `IScriptSystem` and `OnUpdate` never runs.
- Omitting `[Component]` (or a discriminator) on a script/component: reflection scanning skips it and prefab JSON cannot resolve `$type`.
- Expecting a new entity/component to be queryable immediately; changes are buffered until the frame applier runs.
- Using reflection registration in an AOT build, or calling `UseAOTNGameTypesInThisAssembly()` without `AddJsonContext` and `[JsonSerializable]` declarations.
- Reordering `UseEcs()` and `UseDefaultComponents()`, causing `Transform.WorldMatrix` to stay identity for a frame.
- Reading `Script.Plugin`-backed members from a constructor before `OnEnable`.
- Putting mutable runtime state (caches, wrappers, `WorldMatrix`) into serialized component fields without `[JsonIgnore]`.
- Changing a discriminator constant or serialized property name without treating it as a `NGame.Contracts` major change; existing `.ng.json` files break silently.
- Optimizing the demo project instead of general user layouts (multi-project solutions, plugins, platform heads).