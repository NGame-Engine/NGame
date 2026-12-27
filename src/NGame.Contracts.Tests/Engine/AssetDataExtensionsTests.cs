using System.Reflection;
using AwesomeAssertions;
using NGame.Engine;

[assembly:
	AssetDataExtension(
		".svg",
		"NGame.Contracts.Tests.Engine.AssetDataExtensionsTests+ExtensionTarget"
	)]

namespace NGame.Contracts.Tests.Engine;



public class AssetDataExtensionsTests
{
	[Theory]
	[InlineData("png", ".png")]
	[InlineData("  PNG  ", ".png")]
	[InlineData(".Wav ", ".wav")]
	[InlineData(".Wav", ".wav")]
	[InlineData(".7z", ".7z")]
	[InlineData(".tar.gz", ".tar.gz")]
	public void TryNormalize_ValidExtension_ReturnsNormalized(
		string extension,
		string expected
	)
	{
		var result = AssetDataExtensions.TryNormalize(extension, out var normalized);

		result.Should().BeTrue();
		normalized.Should().Be(expected);
	}


	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData(".")]
	[InlineData("*.png")]
	[InlineData("a/b")]
	[InlineData("..png")]
	[InlineData(".png.")]
	public void TryNormalize_InvalidExtension_ReturnsFalse(string? extension)
	{
		var result = AssetDataExtensions.TryNormalize(extension, out var normalized);

		result.Should().BeFalse();
		normalized.Should().BeEmpty();
	}


	[Fact]
	public void AssemblyAttribute_IsDiscoverable()
	{
		var attributes = GetType()
			.Assembly.GetCustomAttributes<AssetDataExtensionAttribute>()
			.ToList();

		attributes.Should().ContainSingle(x =>
			x.Extension == ".svg" &&
			x.Discriminator ==
			"NGame.Contracts.Tests.Engine.AssetDataExtensionsTests+ExtensionTarget"
		);
	}


	private class ExtensionTarget;
}
