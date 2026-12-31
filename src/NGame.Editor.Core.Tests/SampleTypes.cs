using System.Numerics;
using System.Text.Json.Serialization;
using NGame.Engine;

namespace NGame.Editor.Core.Tests;



[Asset(
	Discriminator = "Test.SampleAsset",
	Name = "Sample Asset",
	DataExtensions = [".sample"]
)]
public class SampleAsset : Asset
{
	public string Name { get; set; } = "";
	public int Count { get; set; }
}



[Component(Discriminator = "Test.SampleComponent", Name = "Sample Component")]
public class SampleComponent
{
	public Vector3 Position { get; set; }
	public bool Enabled { get; set; }
	public SampleAsset? Asset { get; set; }
	public List<int> Numbers { get; set; } = [];
}



// Resolved by discriminator string in test JSON, never referenced by type in code.
// ReSharper disable once UnusedType.Global
[Component(Discriminator = "Test.VectorComponent")]
public class VectorComponent
{
	public Vector2 Offset { get; set; }
	public Vector3 Position { get; set; }
	public Vector4 Color { get; set; }
	public IntVector2 IntOffset { get; set; }
	public IntVector3 IntPosition { get; set; }
	public IntVector4 IntColor { get; set; }
}



// Resolved by discriminator string in test JSON, never referenced by type in code.
// ReSharper disable once UnusedType.Global
[Component(Discriminator = "Test.ListComponent")]
public class ListComponent
{
	public List<int> Numbers { get; set; } = [];
	public int[] Array { get; set; } = [];
	public List<SampleEntry> Entries { get; set; } = [];
}



// Only reached as the element type of ListComponent.Entries.
// ReSharper disable once UnusedType.Global
public struct SampleEntry
{
	public Vector3 Position { get; set; }
	public bool Enabled { get; set; }
	public SampleAsset? Asset { get; set; }
}



// Resolved by discriminator string in test JSON, never referenced by type in code.
// ReSharper disable once UnusedType.Global
[Component(Discriminator = "Test.EnumComponent")]
public class EnumComponent
{
	public ViewType Mode { get; set; }
}



// Resolved by discriminator string in test JSON, never referenced by type in code.
// ReSharper disable once UnusedType.Global
[Component(Discriminator = "Test.RequiredComponent")]
public class RequiredComponent
{
	[JsonRequired]
	public int Count { get; set; } = 5;
}



public class NotAComponent
{
	public string Name { get; set; } = "";
}
