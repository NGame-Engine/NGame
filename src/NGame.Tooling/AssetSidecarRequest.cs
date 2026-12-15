namespace NGame.Tooling;



/// <summary>
/// A data file that needs a <c>.ng.json</c> sidecar, as reported by the build.
/// </summary>
public sealed record AssetSidecarRequest(string JsonFilePath, string Discriminator);
