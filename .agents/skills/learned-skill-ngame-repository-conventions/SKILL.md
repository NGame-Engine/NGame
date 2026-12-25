---
name: ngame-repository-conventions
description: Work across the NGame src tree with its solution layout, central packages, project settings, test style, formatting gates, AOT check and template packaging intact.
source: learned
---

# NGame Repository Conventions

## When to Use

Use this skill for changes that span or set up the `src/` tree rather than a single subsystem:

- Adding, moving, or splitting a project and registering it in `NGame.slnx`.
- Adding or upgrading a NuGet package or a project property.
- Creating or editing a test project and its tests.
- Changing shared formatting/build configuration or CI expectations.
- Packaging a library, updating `Directory.Build.props`/`Directory.Packages.props`, or the templates.
- Deciding whether a project must stay AOT/trimming compatible.

## Procedure

1. Place the project in the right solution folder. `NGame.slnx` groups `Engine`, `Editor`, `Platform.Android`, `Platform.Desktop`, `Tooling`, with `NGame.Templates` at the root. Add every new `.csproj` to the matching folder; CI builds the solution, so an unlisted project is untested.

2. Rely on the shared `src/Directory.Build.props` unless a project genuinely differs:
   - It sets `net10.0`, `ImplicitUsings`, `Nullable`, `EnforceCodeStyleInBuild`, plus authoring/packaging metadata, symbols and SourceLink.
   - Do not repeat those properties in a csproj. Override `TargetFramework` only for real exceptions: `netstandard2.0` for the Roslyn generator, `net10.0-android` for the Android platform.
   - Do not override `AssemblyVersion`; the SDK derives it from the package version so tooling can read the Contracts version a game compiled against.

3. Manage every package centrally:
   - Add `<PackageVersion Include="..." Version="..." />` to `src/Directory.Packages.props`; reference it in a csproj with `<PackageReference Include="..." />` and no version.
   - Leave the Roslyn packages (`Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.Analyzers`) at their exact pinned brackets unless you intend to raise the minimum compiler a generator loads into.
   - Keep `PrivateAssets="all"` and explicit `IncludeAssets` on analyzers/test-only packages.

4. Choose the right compatibility settings per project kind:
   - Engine, Contracts and platforms that ship inside a game: `IsAotCompatible`/`IsTrimmable`, `EnableConfigurationBindingGenerator`, `AllowUnsafeBlocks` where needed. A game can only publish AOT when everything it references is AOT-safe.
   - Source generator: `netstandard2.0`, `IsRoslynComponent`, `IncludeBuildOutput=false`, `EnforceExtendedAnalyzerRules`.
   - Editor, tooling, templates and tests are separate applications/tools: `IsPackable=false` (tests) and no AOT requirement. Do not let their needs drive game-facing design.
   - Embed shaders/resources with the project's existing item globs rather than hard-coded paths.

5. Create test projects as `NGame.<Thing>.Tests` mirroring the shipped project:
   - Set `IsPackable=false` and `IsTestProject=true`; reference the project under test.
   - Reference `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `coverlet.collector`, `AwesomeAssertions`, and (when mocking) `NSubstitute` + analyzers; the versions come from the central file.
   - Follow the existing style: `public class XTests`, `[Fact]` methods named `Method_Scenario_Expectation`, and `// Act` / `// Assert` comments.
   - Assert with `AwesomeAssertions` (`.Should()`), not xUnit asserts.

6. Keep formatting as the repository defines it:
   - `.cs`: tabs, UTF-8, `var`, braces on new lines, file-scoped namespaces with three blank lines after, blank lines around types, ~90-column target.
   - `.csproj`/`.props`/`.targets`: two-space indent, `space_before_self_closing`.
   - After edits run `dotnet format --exclude-diagnostics IL2026 IL3050`. The `IL2026`/`IL3050` exclusions are required because the formatter cannot see source-generated configuration code.
   - Before pushing, `dotnet format --no-restore --verify-no-changes --exclude-diagnostics IL2026 IL3050` must pass; CI enforces it.

7. Build and test the same way CI does:
   - `dotnet restore`, then `dotnet build --configuration Release`, then `dotnet test --configuration Release`.
   - Tests are xUnit; a project that is not in `NGame.slnx` will not be discovered.

8. Validate AOT when touching game-facing libraries:
   - `NGame.Engine.AotTest` is `PublishAot`, published for `linux-x64` after installing `clang` and `zlib1g-dev`, and the binary is executed in CI.
   - Add or adjust it when a new engine/plugin registration path must survive trimming or native AOT.

9. Package libraries consistently:
   - Set `PackageId`, placeholder `VersionPrefix` (`0.0.1`), `Description`, `PackageReadmeFile`, `PackageIcon`, and `PackageTags`.
   - Pack `README.md`, the icon, and any `buildTransitive/*.props|targets` at the paths the consumers import.
   - Do not add compatibility shims or obsolete overloads; NGame has no downstream users yet and the cleaner API wins.

10. Update templates when the game-facing setup changes:
    - Content lives under `NGame.Templates/content/<Template>/` with `.template.config/template.json` (`shortName`, `sourceName`).
    - Keep the template's `Program.cs` using the documented `AddNGame`/`UseNGame` flow and its csproj referencing the platform package.
    - `NGame.Templates.csproj` includes `content/**`; keep `Compile Remove="**\*"` so template sources are not compiled by the package project.

11. Add doc comments only where game authors read them: `NGame.Contracts`, `NGame.Engine`, `NGame.Platform.*`. Public types in `NGame.Tooling`, the editor, generators and tests are repository-internal and need comments only when a contributor needs the why. Do not write comments that restate the code or reference internal architecture.

## Pitfalls

- Adding a project to disk but not to `NGame.slnx`, so CI never builds or tests it.
- Putting a version on a `PackageReference` instead of `Directory.Packages.props`, breaking central management.
- Raising the pinned Roslyn versions casually; a host with an older compiler then rejects the analyzer with CS8032.
- Adding `TargetFramework`/`Nullable`/`ImplicitUsings` per project instead of inheriting them, causing drift from the default target.
- Overriding `AssemblyVersion`, which breaks the editor's Contracts version check without failing the build.
- Making an editor/tooling project justify AOT constraints, or leaving a game-facing library trimming-unsafe.
- Forgetting `IsPackable=false`/`IsTestProject=true`, so a test project packs or is skipped.
- Using xUnit assertions or a different naming scheme instead of the repository's `AwesomeAssertions` and `Method_Scenario_Expectation` style.
- Committing unformatted code or running `dotnet format` without `--exclude-diagnostics IL2026 IL3050`, producing false diagnostics from generated binding code.
- Forgetting to pack `buildTransitive` props/targets, so consumers lose the asset pipeline or source generator.
- Letting the template project compile its `content/**` sources or excluding them from the package, breaking `dotnet new ngame.desktop`.
- Adding compatibility shims for old public APIs; the project deliberately has none.