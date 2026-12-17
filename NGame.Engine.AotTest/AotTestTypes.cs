using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Engine.AotTest;



[Asset(Discriminator = "NGame.Engine.AotTest.ProbeAsset")]
public class ProbeAsset : Asset
{
	public int Value { get; set; }
}



[Component(Discriminator = "NGame.Engine.AotTest.ProbeComponent")]
public struct ProbeComponent
{
	public float Value { get; set; }
}



[JsonSerializable(typeof(ProbeAsset))]
[JsonSerializable(typeof(ProbeComponent))]
internal partial class AotTestContext : JsonSerializerContext;
