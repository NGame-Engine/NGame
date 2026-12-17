using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine.Numerics;



public class IntVector4ExtensionsTests
{
	[Fact]
	public void ColorAliases_MapToComponents()
	{
		var vector = new IntVector4(1, 2, 3, 4);

		vector.R.Should().Be(1);
		vector.G.Should().Be(2);
		vector.B.Should().Be(3);
		vector.A.Should().Be(4);
	}


	[Fact]
	public void RectangleAliases_MapToComponents()
	{
		var vector = new IntVector4(1, 2, 30, 40);

		vector.Width.Should().Be(30);
		vector.Height.Should().Be(40);
		vector.Position.Should().Be(new IntVector2(1, 2));
		vector.Size.Should().Be(new IntVector2(30, 40));
	}


	[Fact]
	public void Aliases_AreReadableFromTemporaryValues()
	{
		new IntVector4(1, 2, 3, 4).R.Should().Be(1);
	}


	[Fact]
	public void WithPosition_ReplacesXAndY()
	{
		var original = new IntVector4(1, 2, 3, 4);

		original.WithPosition(new IntVector2(9, 8)).Should().Be(new IntVector4(9, 8, 3, 4));
	}


	[Fact]
	public void WithSize_ReplacesZAndW()
	{
		var original = new IntVector4(1, 2, 3, 4);

		original.WithSize(new IntVector2(9, 8)).Should().Be(new IntVector4(1, 2, 9, 8));
	}
}
