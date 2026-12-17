using System.Numerics;
using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine.Numerics;



public class IntVector4Tests
{
	[Fact]
	public void Constructors_SetComponents()
	{
		new IntVector4(1, 2, 3, 4).Should().Be(new IntVector4(1, 2, 3, 4));
		new IntVector4(5).Should().Be(new IntVector4(5, 5, 5, 5));
		new IntVector4(new IntVector2(1, 2), 3, 4).Should().Be(new IntVector4(1, 2, 3, 4));
		new IntVector4(new IntVector3(1, 2, 3), 4).Should().Be(new IntVector4(1, 2, 3, 4));
		new IntVector4(new IntVector2(1, 2), new IntVector2(3, 4))
			.Should()
			.Be(new IntVector4(1, 2, 3, 4));
	}


	[Fact]
	public void StaticConstants_AreUnitVectorsAndZero()
	{
		IntVector4.Zero.Should().Be(new IntVector4(0, 0, 0, 0));
		IntVector4.One.Should().Be(new IntVector4(1, 1, 1, 1));
		IntVector4.UnitX.Should().Be(new IntVector4(1, 0, 0, 0));
		IntVector4.UnitY.Should().Be(new IntVector4(0, 1, 0, 0));
		IntVector4.UnitZ.Should().Be(new IntVector4(0, 0, 1, 0));
		IntVector4.UnitW.Should().Be(new IntVector4(0, 0, 0, 1));
	}


	[Fact]
	public void ArithmeticOperators_ApplyToEachComponent()
	{
		var a = new IntVector4(6, -4, 2, 8);
		var b = new IntVector4(3, 2, -1, 4);

		(a + b).Should().Be(new IntVector4(9, -2, 1, 12));
		(a - b).Should().Be(new IntVector4(3, -6, 3, 4));
		(-a).Should().Be(new IntVector4(-6, 4, -2, -8));
		(a * b).Should().Be(new IntVector4(18, -8, -2, 32));
		(a / b).Should().Be(new IntVector4(2, -2, -2, 2));
		(a * 2).Should().Be(new IntVector4(12, -8, 4, 16));
		(2 * a).Should().Be(new IntVector4(12, -8, 4, 16));
		(a / 2).Should().Be(new IntVector4(3, -2, 1, 4));
	}


	[Fact]
	public void LengthSquared_SumsSquaredComponents()
	{
		new IntVector4(1, 2, 2, 4).LengthSquared().Should().Be(25);
	}


	[Fact]
	public void Deconstruct_ReturnsComponents()
	{
		var (x, y, z, w) = new IntVector4(1, 2, 3, 4);

		x.Should().Be(1);
		y.Should().Be(2);
		z.Should().Be(3);
		w.Should().Be(4);
	}


	[Fact]
	public void Equality_ComparesComponents()
	{
		var vector = new IntVector4(1, 2, 3, 4);

		(vector == new IntVector4(1, 2, 3, 4)).Should().BeTrue();
		(vector != new IntVector4(4, 3, 2, 1)).Should().BeTrue();
		vector.Equals((object)new IntVector4(1, 2, 3, 4)).Should().BeTrue();
		vector.GetHashCode().Should().Be(new IntVector4(1, 2, 3, 4).GetHashCode());
	}


	[Fact]
	public void Conversions_ToAndFromVector4()
	{
		Vector4 floatingPoint = new IntVector4(1, 2, 3, 4);
		floatingPoint.Should().Be(new Vector4(1, 2, 3, 4));

		var integer = (IntVector4)new Vector4(1.9f, -1.9f, 0.5f, -0.5f);
		integer.Should().Be(new IntVector4(1, -1, 0, 0));
	}


	[Fact]
	public void ToString_FormatsComponents()
	{
		new IntVector4(1, -2, 3, 4).ToString().Should().Be("{X:1 Y:-2 Z:3 W:4}");
	}
}
