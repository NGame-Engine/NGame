; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
NG0001 | NGame.Registration | Error | Duplicate discriminator
NG0002 | NGame.Registration | Error | Generic type needs an explicit discriminator
NG0003 | NGame.Registration | Error | AssetAttribute on a type that is not an Asset
NG0005 | NGame.Registration | Warning | Generated registration is never called
NG0006 | NGame.Registration | Error | Type is not accessible from this assembly