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
	public void Pairs_MapToComponents()
	{
		var vector = new IntVector4(1, 2, 30, 40);

		vector.XY.Should().Be(new IntVector2(1, 2));
		vector.ZW.Should().Be(new IntVector2(30, 40));
	}


	[Fact]
	public void Aliases_AreReadableFromTemporaryValues()
	{
		new IntVector4(1, 2, 3, 4).R.Should().Be(1);
		new IntVector4(1, 2, 3, 4).XY.Should().Be(new IntVector2(1, 2));
	}


	[Fact]
	public void WithXY_ReplacesXAndY()
	{
		var original = new IntVector4(1, 2, 3, 4);

		original.WithXY(new IntVector2(9, 8)).Should().Be(new IntVector4(9, 8, 3, 4));
	}


	[Fact]
	public void WithZW_ReplacesZAndW()
	{
		var original = new IntVector4(1, 2, 3, 4);

		original.WithZW(new IntVector2(9, 8)).Should().Be(new IntVector4(1, 2, 9, 8));
	}
}
