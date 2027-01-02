using AwesomeAssertions;
using NGame.Editor.Core.Projects;

namespace NGame.Editor.Core.Tests.Projects;



public class DotNetProcessTests
{
	[Theory]
	[InlineData(@"\\?\C:\repos\game\Game.csproj", @"C:\repos\game\Game.csproj")]
	[InlineData(@"\\?\UNC\server\share\Game.csproj", @"\\server\share\Game.csproj")]
	[InlineData(@"C:\repos\game\Game.csproj", @"C:\repos\game\Game.csproj")]
	[InlineData("build", "build")]
	public void NormalizePath_RemovesExtendedPrefix(string input, string expected)
	{
		DotNetProcess.NormalizePath(input).Should().Be(expected);
	}
}
