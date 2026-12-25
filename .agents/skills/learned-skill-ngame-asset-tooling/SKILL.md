---
name: ngame-asset-tooling
description: Build and change NGame's asset pipeline — deterministic ids, sidecar generation, pack indexing, manifests and incremental copying — without breaking build-time output.
source: learned
---

# NGame Asset Tooling

## When to Use

Use this skill when working in `src/NGame.Tooling/`, `src/NGame.Tooling.Cli/`, or the `buildTransitive` targets that feed them:

- Adding a new asset kind, sidecar field, or pack layout rule.
- Changing deterministic asset id derivation or sidecar generation.
- Touching the `ngame index` / `ngame generate-sidecars` commands.
- Debugging missing, stale, duplicated, or pruned files in `_assetpacks/`.
- Adjusting MSBuild asset items (`NgAsset`, `NgAssetData`, `NgPackInput`).

## Procedure

1. Keep the pipeline split by responsibility:
   - `AssetIdFactory` derives ids deterministically from pack name + sidecar path.
   - `AssetSidecarGenerator.CreateMissing` creates `{data}.ng.json` only when absent.
   - `AssetIndexer.Index` copies sources into the pack, writes `assetpack.manifest.json`, and prunes stale files.
   - `AssetIndexEntryList` / `AssetSidecarRequestList` parse the build's intermediate text lists.
   - `NGame.Tooling.Cli` is the only process boundary; it resolves root/tool args and maps exceptions to exit code 1.

2. Preserve id determinism when changing `AssetIdFactory`:
   - Hash `ngame-asset/v1\n{packName}\n{normalizedPath}` with SHA-1, take the first 16 bytes, and set the version/variant nibbles (`bytes[7]`, `bytes[8]`).
   - Normalize separators (`\` → `/`) and trim the leading slash, so Windows and Unix checkouts agree.
   - Never replace this with `Guid.NewGuid()`; ids live on disk in every sidecar and manifest.

3. Generate sidecars additively:
   - Skip any path that already exists; a stale request list must not overwrite hand-edited asset files.
   - Emit `$schema`, `$asset` (discriminator), and `Id` using `AssetConventions` values (`AssetSidecarGenerator.SchemaUrl`, the `$asset` property name).
   - Return created paths relative to the root with `/` separators for logging.
   - Accept an optional `createId` delegate so tests can inject fixed ids.

4. Preserve the build's text file formats when changing parsers:
   - Asset list: five `|`-separated fields `json-source|data-source|compiled|json-link|data-link`, blank lines skipped, empty fields allowed, exactly five fields or throw with the file and line number.
   - Sidecar request list: `json-path|discriminator`, split on the **last** `|` because discriminators never contain it; skip lines without a valid separator.
   - Document that paths may not contain `|`.

5. Apply the indexer's path rules consistently:
   - Resolve every source against the project root; rooted paths stay as-is.
   - A `Link` overrides the source-derived pack path; if only `DataLink` is set, derive the JSON link as `{DataLink}.ng.json`.
   - Pack paths are always relative, `/`-separated, with no `.` or `..` segments; reject rooted or escaping paths.
   - When `CompiledFilePath` is set, it replaces the data **source** while the logical pack path (and therefore the filename) still comes from `DataFilePath`.

6. Preserve the indexer's safety invariants:
   - Reject duplicate asset ids across entries, naming both source files.
   - Reject two assets that would write the same pack path.
   - Require a JSON source and an `Id` string property in every sidecar; a compiled file without a data source is an error.
   - Copy files only when content differs (size + `LastWriteTimeUtc`) and restore the source timestamp on copy, so unchanged builds touch no timestamps.
   - Write the manifest only when bytes differ; order assets by `json` path with `StringComparer.Ordinal` and emit `id`, `json`, optional `data`.
   - Prune files not referenced by the manifest, then delete empty directories. The pack directory is owned by the indexer; never place unrelated files there.

7. Keep the build integration working end to end:
   - `NGame.Engine.props` defines `NgAsset` (`**/*.ng.json`) and `NgAssetData` globs with `Discriminator` metadata; `NGame.Engine.targets` finds missing sidecars, writes `ng-sidecars.txt`, then builds `ng-assets.txt` and runs the CLI.
   - The default index target is incremental on `assets.txt`, `ng-assets.txt`, asset items, and compiled assets; removing an asset is detected through `assets.txt`.
   - `NgAssetPackName` defaults to the project name and `NgAssetManifestFileName` comes from `AssetConventions.PackManifestFileName`; do not hard-code either in a second place.
   - The tool is built inside the project build under `NgPackToolConfiguration` (`$(Configuration)NgTool`) with `RemoveProperties="TargetFramework;...;BuildingSolutionFile;..."` because the solution builds the tool concurrently; keep that separation.

8. Test through `src/NGame.Tooling.Tests/`:
   - Cover determinism (same input → same id, separators agree, pack/name changes differ), additive sidecars, duplicate id/path rejection, link/compiled path resolution, timestamp-preserving copies, manifest ordering, and pruning.
   - Run `dotnet test` for the tooling tests and `dotnet format --exclude-diagnostics IL2026 IL3050`.

## Pitfalls

- Using `Guid.NewGuid()` for asset ids, or changing the id input order/namespace, silently reassigning every asset on the next build.
- Overwriting an existing sidecar from a stale request list, destroying hand-edited content.
- Building pack paths with `Path.Combine` or `Path.GetRelativePath` and leaving `\` separators or `..` segments in the manifest, breaking pack lookup on another OS.
- Splitting request-list lines on the first `|` instead of the last, truncating paths with separators.
- Copying based only on existence or size, or skipping `LastWriteTimeUtc` restoration, causing endless rebuilds.
- Writing the manifest unconditionally, which defeats incremental builds and changes package output every time.
- Pruning by a keep-set that omits the manifest or a data file, deleting live output; or letting arbitrary files live in the pack directory, which pruning then removes.
- Allowing duplicate ids or colliding pack paths to pass, producing a manifest that resolves the wrong asset.
- Deriving the data pack path from the compiled file instead of the logical data path, renaming assets when a plugin compiles them.
- Hard-coding `_assetpacks`, the manifest filename, or the `$asset`/`Id` property names instead of using `AssetConventions`.
- Reusing the solution `$(Configuration)` for the nested tool build, or letting solution-level global properties leak into it, so the tool build races or builds the wrong output.
- Treating the asset list as user-editable rather than an intermediate file written by MSBuild.