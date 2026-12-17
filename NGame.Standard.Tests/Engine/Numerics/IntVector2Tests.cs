using System.Numerics;
using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine.Numerics;



public class IntVector2Tests
{
	[Fact]
	public void Constructor_SetsComponents()
	{
		var vector = new IntVector2(1, -2);

		vector.X.Should().Be(1);
		vector.Y.Should().Be(-2);
	}


	[Fact]
	public void ValueConstructor_RepeatsValue()
	{
		new IntVector2(3).Should().Be(new IntVector2(3, 3));
	}


	[Fact]
	public void StaticConstants_AreUnitVectorsAndZero()
	{
		IntVector2.Zero.Should().Be(new IntVector2(0, 0));
		IntVector2.One.Should().Be(new IntVector2(1, 1));
		IntVector2.UnitX.Should().Be(new IntVector2(1, 0));
		IntVector2.UnitY.Should().Be(new IntVector2(0, 1));
	}


	[Fact]
	public void ArithmeticOperators_ApplyToEachComponent()
	{
		var a = new IntVector2(6, -4);
		var b = new IntVector2(3, 2);

		(a + b).Should().Be(new IntVector2(9, -2));
		(a - b).Should().Be(new IntVector2(3, -6));
		(-a).Should().Be(new IntVector2(-6, 4));
		(a * b).Should().Be(new IntVector2(18, -8));
		(a / b).Should().Be(new IntVector2(2, -2));
	}


	[Fact]
	public void ScalarOperators_ApplyToEachComponent()
	{
		var vector = new IntVector2(3, -4);

		(vector * 2).Should().Be(new IntVector2(6, -8));
		(2 * vector).Should().Be(new IntVector2(6, -8));
		(vector / 2).Should().Be(new IntVector2(1, -2));
	}


	[Fact]
	public void LengthSquared_SumsSquaredComponents()
	{
		new IntVector2(3, 4).LengthSquared().Should().Be(25);
	}


	[Fact]
	public void Deconstruct_ReturnsComponents()
	{
		var (x, y) = new IntVector2(1, 2);

		x.Should().Be(1);
		y.Should().Be(2);
	}


	[Fact]
	public void Equality_ComparesComponents()
	{
		var vector = new IntVector2(1, 2);

		(vector == new IntVector2(1, 2)).Should().BeTrue();
		(vector != new IntVector2(2, 1)).Should().BeTrue();
		vector.Equals((object)new IntVector2(1, 2)).Should().BeTrue();
		vector.GetHashCode().Should().Be(new IntVector2(1, 2).GetHashCode());
	}


	[Fact]
	public void ImplicitConversionToVector2_WidensComponents()
	{
		Vector2 vector = new IntVector2(1, -2);

		vector.Should().Be(new Vector2(1, -2));
	}


	[Fact]
	public void ExplicitConversionFromVector2_TruncatesComponents()
	{
		var vector = (IntVector2)new Vector2(1.9f, -1.9f);

		vector.Should().Be(new IntVector2(1, -1));
	}


	[Fact]
	public void ImplicitWidening_ToIntVector3_FillsZWithZero()
	{
		IntVector3 vector = new IntVector2(1, 2);

		vector.Should().Be(new IntVector3(1, 2, 0));
	}


	[Fact]
	public void ImplicitWidening_ToIntVector4_FillsZAndWWithZero()
	{
		IntVector4 vector = new IntVector2(1, 2);

		vector.Should().Be(new IntVector4(1, 2, 0, 0));
	}


	[Fact]
	public void ToString_FormatsComponents()
	{
		new IntVector2(1, -2).ToString().Should().Be("{X:1 Y:-2}");
	}
}
