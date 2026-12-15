using NGame.Assets;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public class AssetTypeDescriptor(IAssetSerializer serializer, Type type)
{
	public IAssetSerializer Serializer { get; } = serializer;
	public Type Type { get; } = type;
}
