---
name: ngame-editor-development
description: Extend the NGame editor (Core project model and Avalonia App) with new widgets, sessions, inspectors and asset operations while preserving its build-load-edit lifecycle.
source: learned
---

# NGame Editor Development

## When to Use

Use this skill when working in `src/NGame.Editor.Core/` or `src/NGame.Editor.App/`:

- Adding a UI widget, window, view model, or view to the Avalonia app.
- Changing how a solution/project is read, built, or loaded.
- Adding type discovery, inspector fields, asset references, or prefab editing.
- Touching session lifetime, reload, compatibility checks, or JSON composition.
- Wiring a new feature into application startup.

## Procedure

1. Put logic in the right project:
   - `NGame.Editor.Core` is the UI-free project model. It references only `NGame.Contracts` (plus `ErrorOr` and hosting abstractions) and must not reference `NGame.Engine` or Avalonia.
   - `NGame.Editor.App` is Avalonia + ReactiveUI + Microsoft DI. It references Core.
   - Editor projects ship separately from games, so their AOT/trimming compatibility does not drive design; do not add engine constraints for them.

2. Follow the Add/Use startup split for every feature:
   - `AddX(this IHostApplicationBuilder)` registers services and views.
   - `UseX(this IAvaloniaApp)` performs runtime wiring (open windows, subscribe events, resolve singletons).
   - In `Program.Main`, chain `Add...` calls on the builder, then `BuildAvaloniaApp`, then chain `Use...` calls, then `app.Run(args)`.
   - Keep `BuildAvaloniaApp()` as the visual-designer entry point; do not remove or inline it.

3. Respect the Avalonia/Splat container bootstrap in `AvaloniaBuilder`:
   - Call `builder.Services.UseMicrosoftDependencyResolver()` and `Locator.CurrentMutable.InitializeSplat()` in `Create()`.
   - Build the service provider only after `appBuilder.UseReactiveUI(...)` and `SetupWithClassicDesktopLifetime`, because ReactiveUI adds registrations during startup.
   - `ViewLocator` must resolve `ViewRegistration` from Splat; register views before the first window needs them.

4. Add MVVM screens with ReactiveUI:
   - View models derive from `ReactiveObject` (or are composed of them) and use `RaiseAndSetIfChanged` for settable properties.
   - Derived state uses `ObservableAsPropertyHelper` + `ToProperty`; collections use `ObservableCollectionExtended<T>` / `ObservableCollection<T>`.
   - Views are Avalonia `Control`s with compiled bindings (`AvaloniaUseCompiledBindingsByDefault`).
   - Register with `builder.AddView<TView, TViewModel>()`; the view model type must match the one `ViewLocator` receives.
   - Register widget view models with `app.RegisterWidget<TViewModel>()` so `IWidgetStore`/`UserLayoutMapper` can place them in a saved layout.

5. Handle UI-thread affinity explicitly:
   - Use `IUiThreadDispatcher.DoOnUiThread` for work that must run on the UI thread.
   - Use `UiThreadScheduler.Capture()` for System.Reactive pipelines, because ReactiveUI 28's scheduler type is not `IScheduler`.
   - Build long work (solution build/load) on background `Task`s and publish results through the UI thread.

6. Load a game through `ISolutionSessionFactory`, not ad hoc reflection:
   - Read layout with `ISolutionLayoutReader`: `dotnet sln <file> list` for a `.sln`, or a single `.csproj` treated as a one-project solution.
   - Resolve the main project: chosen project if valid, else `OnlyExecutableProject`.
   - Build with `ISolutionBuilder` (`dotnet build -c Debug`), then read each output with `dotnet msbuild -getProperty:TargetPath`.
   - Load assemblies into the collectible `ProjectAssemblyContext`; the context shares assemblies the editor already has so engine/contracts types are identical on both sides.
   - Walk the reference graph starting from the built roots; keep every assembly that references `NGame.Contracts` or `NGame.Engine`, so split projects and plugins contribute types.
   - Check `ContractsCompatibility` before touching any loaded type; refuse with the assembly name and both versions.

7. Compose JSON from the loaded assemblies:
   - Find every `INGameSerializationContribution`, add its converters and `IJsonTypeInfoResolver`s to one `JsonSerializerOptions`.
   - Add the reflection `DefaultJsonTypeInfoResolver` last so contributed resolvers win.
   - Read with `NumberHandling = AllowReadingFromString` where files may carry numbers as strings.

8. Discover types with the shared attributes:
   - `ProjectTypeScanner` collects non-abstract `Asset` subclasses and `INGameScript`/`[Component]` types, ordered by name.
   - Use `GetLoadableTypes` to tolerate `ReflectionTypeLoadException`; never let one bad type abort the scan.

9. Edit files as JSON, not as round-tripped CLR objects:
   - `AssetDocument` owns a `JsonObject`, marks dirty, and saves via temp file + `File.Move(overwrite: true)`.
   - `PrefabDocument`/`PrefabEntity`/`PrefabComponent` wrap `JsonNode`s; edits mutate the node, then call `MarkChanged()` or `MarkStructureChanged()`.
   - Preserve unknown properties and unrecognized components; only write the properties the inspector edits.
   - Use `AssetConventions`/`PrefabConventions`/`TransformConventions` constants (`$asset`, `$type`, `Id`, `Components`, `Children`, `Name`).
   - Asset references are `{ "$asset": <discriminator>, "Id": <guid> }`; resolve display data through `IAssetFileIndex`.

10. Build inspector schemas reflectively but defensively:
    - Enumerate public readable+writable instance properties, skip `[JsonIgnore]` and indexers.
    - Skip `Transform.ParentId` (derived from the prefab tree) and `Asset.Id`.
    - Map `Asset`-typed properties to an asset-reference editor, bools to a checkbox, scalars to text, everything else to a JSON editor.
    - Return `EditorElement.Unsupported(...)` for unknown discriminators instead of throwing.
    - Infer "scalar" through the game's serializer, not the CLR type alone.

11. Use `ErrorOr` for expected failures:
    - Return `ErrorOr<T>` from Core operations; wrap throwing code with `TryHelper.Try`.
    - At the App edge, `.ThenDo(...).ElseDo(...)` and log through `IEditorLogger`/`ILogger`.
    - A project that fails to build is logged and skipped; other projects still load.

12. Manage session and file-watch lifetime:
    - `ISolutionSession` is `IDisposable`; dispose unloads the `AssemblyLoadContext`. Close the current session before loading a new one.
    - Never use types/assemblies after unload; resolve everything needed into plain data first.
    - `AssetFileIndex` uses a debounced `FileSystemWatcher` and skips `bin`, `obj`, `.git`, `.vs`, `.idea`, `_assetpacks`.

13. Verify:
    - Build the editor solution and run `NGame.Editor.Core.Tests` and `NGame.Editor.App.Tests`.
    - Run `dotnet format --exclude-diagnostics IL2026 IL3050`.
    - Exercise the flow via the demo/launcher: open a solution, build, edit an asset, save, reload.

## Pitfalls

- Referencing `NGame.Engine` or Avalonia from `NGame.Editor.Core`, coupling the tool model to UI or a specific engine build.
- Building the service provider before Avalonia's classic desktop lifetime is set up, so ReactiveUI registrations are lost or duplicate.
- Forgetting `builder.AddView<TView, TViewModel>()`, so `ViewLocator` throws "No view registered".
- Registering a widget view model without `RegisterWidget<T>()`, leaving it missing from saved layouts.
- Touching loaded game types before `ContractsCompatibility` passes; assembly binding would silently hand the game the editor's Contracts.
- Keeping references to types or assemblies after `ISolutionSession.Dispose()` unloads the collectible context.
- Building all project heads instead of the chosen main project, slowing loads and touching platforms the user did not target.
- Treating a single `.csproj` as unsupported; it must open as a one-project solution.
- Round-tripping an asset through CLR deserialization and reserialization, dropping unknown properties or reformatting untouched fields.
- Writing `Transform.ParentId` or `Asset.Id` from the inspector instead of deriving/skipping them.
- Letting one failing project abort the whole solution load instead of logging and skipping it.
- Saving JSON directly over the file without the temp-file move, risking a truncated asset on crash.
- Using `Guid.NewGuid()` for element ids in schema building where stable identity is expected, or regenerating entity `Id`s on load.
- Doing file/JSON work on the UI thread or ReactiveUI work off it without `UiThreadScheduler`, causing cross-thread exceptions.
- Using exception control flow for user errors instead of returning `ErrorOr` and reporting through the editor log.