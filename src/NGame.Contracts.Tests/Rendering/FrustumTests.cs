using System.Numerics;
using AwesomeAssertions;
using NGame.Rendering;

namespace NGame.Contracts.Tests.Rendering;



public class FrustumTests
{
	[Fact]
	public void Intersects_ReturnsTrueForPointInsideIdentityClipVolume()
	{
		var frustum = Frustum.FromViewProjection(Matrix4x4.Identity);

		frustum.Intersects([Vector3.Zero]).Should().BeTrue();
	}


	[Fact]
	public void Intersects_ReturnsFalseForPointOutsideIdentityClipVolume()
	{
		var frustum = Frustum.FromViewProjection(Matrix4x4.Identity);

		frustum.Intersects([new Vector3(2f, 0f, 0f)]).Should().BeFalse();
	}
}
