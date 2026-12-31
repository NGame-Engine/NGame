using AwesomeAssertions;
using NGame.Engine;

namespace NGame.Engine.Tests.Assets;



public class DefaultAssetDataExtensionsTests
{
	[Fact]
	public void DefaultAssetsDeclareTheirDataExtensions()
	{
		AssetAttribute
			.GetDataExtensions(typeof(Texture))
			.Should()
			.Equal([".png"]);

		AssetAttribute
			.GetDataExtensions(typeof(AudioClip))
			.Should()
			.Equal([".wav"]);
	}
}
