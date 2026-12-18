using NGame.Assets;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130


[Asset(Discriminator = PrefabConventions.Discriminator, Name = "Prefab")]
public sealed class Prefab : Asset
{
	public string Name { get; set; } = "";
	public List<object> Components { get; init; } = [];
	public List<Prefab> Children { get; init; } = [];


	public override string ToString() =>
		$"Prefab '{Name}' ({Id})";
}
