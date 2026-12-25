---
name: ngame-contracts-conventions
description: Change NGame.Contracts safely by preserving file-format constants, discriminator identity and the directional versioning promise tools rely on.
source: learned
---

# NGame Contracts Conventions

## When to Use

Use this skill when touching anything in `src/NGame.Contracts/` or when a change affects what a game and a tool must agree on:

- Adding or editing an asset base type, `[Asset]` / `[Component]` attribute, or a script marker.
- Introducing or renaming a convention constant (property names, discriminators, file suffixes).
- Bumping the Contracts package version or reasoning about game/tool compatibility.
- Adding JSON converters or resolver metadata an assembly hands to tooling.
- Deciding whether code belongs in Contracts or in `NGame.Engine`.

## Procedure

1. Confirm the change belongs in Contracts. Contracts holds only the small, stable surface that a game and a tool both need: `Asset`, `INGameScript`, the `Asset`/`Component` attributes, file-format names/discriminators, transform composition, and `INGameSerializationContribution`. It must not reference `NGame.Engine`; a tool depends on Contracts alone.

2. Extend the type model through the existing markers:
   - Assets derive from `Asset` (which carries `Guid Id { get; init; }`) and are annotated with `[Asset(Name = ..., Discriminator = ...)]`.
   - Components/scripts are classes or structs annotated with `[Component(Name = ..., Discriminator = ...)]`; scripts additionally implement `INGameScript`.
   - Give game-defined types an explicit discriminator rather than relying on the fallback, because the fallback is the fully qualified type name and breaks saved scenes when the type is renamed or moved.

3. Treat names as the persisted file format. When adding a constant:
   - Put it in the right conventions class (`AssetConventions`, `PrefabConventions`, `TransformConventions`, `BuiltInDiscriminators`).
   - Match the exact JSON shape already written: `$asset`, `$type`, `Id`, `Name`, `Children`, `Components`, `Position`, `EulerAngles`, `Scale`, `ParentId`.
   - Add a doc comment describing what the constant means to a game author or tool, not how the engine uses it internally.

4. Keep built-in discriminators stable. `BuiltInDiscriminators` and the engine's `[Component(Discriminator = ...)]` values are part of every saved `.ng.json`; a rename moves the files.

5. Classify the version bump before merging:
   - Minor: adding an attribute member, convention constant, or new type.
   - Patch: a fix that changes no type, member, or constant value.
   - Major: renaming/removing a type, adding/removing/reordering members, or changing the value of a convention constant (even keeping its name).
   - Leave `AssemblyVersion` unoverridden so it tracks the package version; a tool reads the Contracts version from the game's assembly references.

6. Respect the directional compatibility rule a tool applies, comparing game version `g` with tool version `e`:
   - `g.major == 0` or `e.major == 0` → supported (no promise yet).
   - `g.major != e.major` → unsupported.
   - `g.major == e.major && g.minor <= e.minor` → supported.
   - `g.major == e.major && g.minor > e.minor` → unsupported.
   - Patch versions are never compared.

7. Route serialization additions through `INGameSerializationContribution`: expose an assembly's `IJsonTypeInfoResolver` set and `JsonConverter` set so a tool composes whatever the loaded assemblies hand it. Do not assume a single assembly or one global context.

8. Preserve transform composition. `TransformHelper.GenerateMatrix` and `NormalizeDegreesToRadians` define how tools preview a scene; engine and tool must produce the same matrix. Use the same yaw/pitch/roll and Z-negation convention.

9. Verify:
   - Build and run Contracts tests (`src/NGame.Contracts.Tests`).
   - Run `dotnet format --exclude-diagnostics IL2026 IL3050`.
   - If a constant value changed, search for existing `.ng.json` fixtures and the editor's `ContractsCompatibility` check, and state the migration impact.

## Pitfalls

- Changing a constant's value while keeping its name: every caller still compiles, but existing `.ng.json` files silently stop resolving. This needs a deliberate major bump and a file migration; no test catches it.
- Omitting an explicit discriminator: the fallback is `Type.FullName`, so renaming the namespace or class breaks saved scenes.
- Adding an engine or tooling dependency to Contracts, breaking the "tool depends on Contracts alone" rule.
- Treating compatibility as symmetric: an older tool must refuse a newer game, but a newer tool reading an older game is normal.
- Comparing patch versions or trusting `0.x` versions, where semantic versioning makes no promise.
- Overriding `AssemblyVersion`, which makes the tool's version check read a constant value and stop working without failing.
- Treating JSON formats contributed by a game or plugin as part of the Contracts contract; those come from `INGameSerializationContribution` implementations and are not versioned by Contracts.
- Editing files under `NGame.Contracts` as if they were engine internals; every public member is a promise to games and tools.