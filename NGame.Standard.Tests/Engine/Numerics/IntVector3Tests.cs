using System.Numerics;
using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine.Numerics;



public class IntVector3Tests
{
	[Fact]
	public void Constructors_SetComponents()
	{
		new IntVector3(1, 2, 3).Should().Be(new IntVector3(1, 2, 3));
		new IntVector3(5).Should().Be(new IntVector3(5, 5, 5));
		new IntVector3(new IntVector2(1, 2), 3).Should().Be(new IntVector3(1, 2, 3));
	}


	[Fact]
	public void StaticConstants_AreUnitVectorsAndZero()
	{
		IntVector3.Zero.Should().Be(new IntVector3(0, 0, 0));
		IntVector3.One.Should().Be(new IntVector3(1, 1, 1));
		IntVector3.UnitX.Should().Be(new IntVector3(1, 0, 0));
		IntVector3.UnitY.Should().Be(new IntVector3(0, 1, 0));
		IntVector3.UnitZ.Should().Be(new IntVector3(0, 0, 1));
	}


	[Fact]
	public void ArithmeticOperators_ApplyToEachComponent()
	{
		var a = new IntVector3(6, -4, 2);
		var b = new IntVector3(3, 2, -1);

		(a + b).Should().Be(new IntVector3(9, -2, 1));
		(a - b).Should().Be(new IntVector3(3, -6, 3));
		(-a).Should().Be(new IntVector3(-6, 4, -2));
		(a * b).Should().Be(new IntVector3(18, -8, -2));
		(a / b).Should().Be(new IntVector3(2, -2, -2));
		(a * 2).Should().Be(new IntVector3(12, -8, 4));
		(2 * a).Should().Be(new IntVector3(12, -8, 4));
		(a / 2).Should().Be(new IntVector3(3, -2, 1));
	}


	[Fact]
	public void LengthSquared_SumsSquaredComponents()
	{
		new IntVector3(1, 2, 2).LengthSquared().Should().Be(9);
	}


	[Fact]
	public void Deconstruct_ReturnsComponents()
	{
		var (x, y, z) = new IntVector3(1, 2, 3);

		x.Should().Be(1);
		y.Should().Be(2);
		z.Should().Be(3);
	}


	[Fact]
	public void Equality_ComparesComponents()
	{
		var vector = new IntVector3(1, 2, 3);

		(vector == new IntVector3(1, 2, 3)).Should().BeTrue();
		(vector != new IntVector3(3, 2, 1)).Should().BeTrue();
		vector.Equals((object)new IntVector3(1, 2, 3)).Should().BeTrue();
		vector.GetHashCode().Should().Be(new IntVector3(1, 2, 3).GetHashCode());
	}


	[Fact]
	public void Conversions_ToAndFromVector3()
	{
		Vector3 floatingPoint = new IntVector3(1, 2, 3);
		floatingPoint.Should().Be(new Vector3(1, 2, 3));

		var integer = (IntVector3)new Vector3(1.9f, -1.9f, 0.5f);
		integer.Should().Be(new IntVector3(1, -1, 0));
	}


	[Fact]
	public void ImplicitWidening_ToIntVector4_FillsWWithZero()
	{
		IntVector4 vector = new IntVector3(1, 2, 3);

		vector.Should().Be(new IntVector4(1, 2, 3, 0));
	}


	[Fact]
	public void ToString_FormatsComponents()
	{
		new IntVector3(1, -2, 3).ToString().Should().Be("{X:1 Y:-2 Z:3}");
	}
}
