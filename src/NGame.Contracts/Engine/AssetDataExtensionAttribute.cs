namespace NGame.Engine;



/// <summary>
/// Declares that files with <see cref="Extension"/> are assets with
/// <see cref="Discriminator"/>. Use it on an assembly to add a data file
/// format to an asset type declared in another assembly.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
public sealed class AssetDataExtensionAttribute(string extension, string discriminator)
	: Attribute
{
	public string Extension { get; } = extension;
	public string Discriminator { get; } = discriminator;
}
