using System.Numerics;
using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Standard.Tests.Engine.DefaultComponents;



public class TransformTests
{
	[Fact]
	public void LocalMatrix_AppliesScaleAndTranslation()
	{
		var transform = new Transform
		{
			Position = new Vector3(1, 2, 3),
			Scale = new Vector3(2)
		};

		var transformed = Vector3.Transform(Vector3.UnitX, transform.LocalMatrix);

		transformed.Should().Be(new Vector3(3, 2, 3));
	}


	[Fact]
	public void TransformChanged_IsResetAfterReadingLocalMatrix()
	{
		var transform = new Transform();
		transform.TransformChanged.Should().BeTrue();

		_ = transform.LocalMatrix;
		transform.TransformChanged.Should().BeFalse();

		transform.Position = Vector3.One;
		transform.TransformChanged.Should().BeTrue();
	}


	[Fact]
	public void ParentChange_MarksTransformChanged()
	{
		var transform = new Transform();
		_ = transform.LocalMatrix;

		transform.ParentId = Guid.NewGuid();

		transform.TransformChanged.Should().BeTrue();
	}
}
