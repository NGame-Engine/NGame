using AwesomeAssertions;
using NGame.Editor.Core.Assets;

namespace NGame.Editor.Core.Tests.Assets;



public class AssetFileConventionsTests
{
	[Theory]
	[InlineData("bin")]
	[InlineData("obj")]
	[InlineData(".git")]
	[InlineData(".vs")]
	[InlineData(".idea")]
	[InlineData("_assetpacks")]
	public void IsIgnoredPath_IgnoresBuildAndToolFolders(string folderName)
	{
		var root = Path.Combine(Path.GetTempPath(), "ngame-asset-conventions");
		var path = Path.Combine(root, "MyGame", folderName, "file.txt");

		AssetFileConventions.IsIgnoredPath(root, path).Should().BeTrue();
	}


	[Fact]
	public void IsIgnoredPath_AllowsRootAndOrdinaryFiles()
	{
		var root = Path.Combine(Path.GetTempPath(), "ngame-asset-conventions");
		var path = Path.Combine(root, "MyGame", "Content", "sprite.png");

		AssetFileConventions.IsIgnoredPath(root, root).Should().BeFalse();
		AssetFileConventions.IsIgnoredPath(root, path).Should().BeFalse();
	}
}
