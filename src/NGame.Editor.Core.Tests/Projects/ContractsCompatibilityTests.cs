using AwesomeAssertions;
using NGame.Editor.Core.Projects;
using NGame.Engine;

namespace NGame.Editor.Core.Tests.Projects;



public class ContractsCompatibilityTests
{
	[Fact]
	public void SupportsTheExactVersionTheEditorHas()
	{
		ContractsCompatibility
			.IsSupported(new Version(1, 4, 2, 0), new Version(1, 4, 2, 0))
			.Should()
			.BeTrue();
	}


	[Fact]
	public void SupportsAnOlderMinorVersion()
	{
		ContractsCompatibility
			.IsSupported(new Version(1, 2, 0, 0), new Version(1, 5, 0, 0))
			.Should()
			.BeTrue();
	}


	[Fact]
	public void RejectsANewerMinorVersion()
	{
		ContractsCompatibility
			.IsSupported(new Version(1, 5, 0, 0), new Version(1, 2, 0, 0))
			.Should()
			.BeFalse();
	}


	[Fact]
	public void IgnoresThePatchVersion()
	{
		ContractsCompatibility
			.IsSupported(new Version(1, 4, 7, 0), new Version(1, 4, 2, 0))
			.Should()
			.BeTrue();
	}


	[Fact]
	public void SupportsAnOlderMajorVersionOnlyWhenItMatches()
	{
		ContractsCompatibility
			.IsSupported(new Version(1, 9, 0, 0), new Version(2, 0, 0, 0))
			.Should()
			.BeFalse();
	}


	[Fact]
	public void RejectsANewerMajorVersion()
	{
		ContractsCompatibility
			.IsSupported(new Version(2, 0, 0, 0), new Version(1, 9, 0, 0))
			.Should()
			.BeFalse();
	}


	[Fact]
	public void AppliesNoRuleBeforeTheFirstRelease()
	{
		ContractsCompatibility
			.IsSupported(new Version(0, 3, 1, 0), new Version(0, 1, 0, 0))
			.Should()
			.BeTrue();
	}


	[Fact]
	public void AppliesNoRuleToAGameThatIsStillBeforeTheFirstRelease()
	{
		ContractsCompatibility
			.IsSupported(new Version(0, 9, 0, 0), new Version(1, 0, 0, 0))
			.Should()
			.BeTrue();
	}


	[Fact]
	public void ComparesTheContractsThisEditorReferences()
	{
		ContractsCompatibility
			.IsSupported(ContractsCompatibility.EditorVersion)
			.Should()
			.BeTrue();
	}


	[Fact]
	public void ReadsTheContractsVersionAGameAssemblyWasBuiltAgainst()
	{
		ContractsCompatibility
			.GetRequiredVersion(typeof(Transform).Assembly)
			.Should()
			.Be(ContractsCompatibility.EditorVersion);
	}


	[Fact]
	public void AcceptsTheEngineThatComesWithThisEditor()
	{
		ContractsCompatibility
			.FindIncompatibility([typeof(Transform).Assembly])
			.Should()
			.BeNull();
	}
}
