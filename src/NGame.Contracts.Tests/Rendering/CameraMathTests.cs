using System.Numerics;
using AwesomeAssertions;
using NGame.Rendering;

namespace NGame.Contracts.Tests.Rendering;



public class CameraMathTests
{
	[Fact]
	public void CreatePerspectiveProjection_MatchesCameraFormula()
	{
		var viewport = new Vector2(800, 600);
		var size = 10f;
		var aspectRatio = viewport.Y / viewport.X;
		var zFlip = Matrix4x4.CreateScale(1f, 1f, -1f);
		var expected =
			zFlip *
			Matrix4x4.CreatePerspective(
				size / 20f,
				size * aspectRatio / 20f,
				0.1f,
				200f
			) *
			zFlip;

		CameraMath.CreatePerspectiveProjection(size, viewport).Should().Be(expected);
	}


	[Fact]
	public void CreateOrthographicProjection_MatchesCameraFormula()
	{
		var viewport = new Vector2(800, 600);
		var size = 10f;
		var aspectRatio = viewport.Y / viewport.X;
		var expected =
			Matrix4x4.CreateOrthographic(
				size,
				size * aspectRatio,
				0.1f,
				200f
			) *
			Matrix4x4.CreateScale(1f, 1f, -1f);

		CameraMath.CreateOrthographicProjection(size, viewport).Should().Be(expected);
	}


	[Fact]
	public void CreateView_InvertsCameraWorldTransform()
	{
		var world = Matrix4x4.CreateTranslation(1f, 2f, 3f);

		var view = CameraMath.CreateView(world);

		view.Should().Be(Matrix4x4.CreateTranslation(-1f, -2f, -3f));
	}


	[Fact]
	public void CreateView_ThrowsForNonInvertibleTransform()
	{
		var singular = Matrix4x4.CreateScale(0f);

		var act = () => CameraMath.CreateView(singular);

		act.Should().Throw<InvalidOperationException>();
	}
}
