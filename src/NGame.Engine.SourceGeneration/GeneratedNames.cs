using System.Text;
using Microsoft.CodeAnalysis.CSharp;

namespace NGame.Engine.SourceGeneration;



internal static class GeneratedNames
{
	public const string TypeName = "NGameRegistration";
	public const string MethodName = "UseAOTNGameTypesInThisAssembly";


	public static string GetNamespace(string? assemblyName)
	{
		if (string.IsNullOrWhiteSpace(assemblyName)) return "NGame.Generated";

		var builder = new StringBuilder();

		foreach (var segment in assemblyName!.Split('.'))
		{
			if (builder.Length > 0) builder.Append('.');
			builder.Append(SanitizeNamespaceSegment(segment));
		}

		return builder.ToString();
	}


	public static string GetHintName(string? assemblyName)
	{
		var builder = new StringBuilder();

		foreach (var character in assemblyName ?? "")
		{
			builder.Append(char.IsLetterOrDigit(character) || character == '.' ? character : '_');
		}

		if (builder.Length == 0) builder.Append("NGame.Generated");

		return builder
			.Append('.')
			.Append(TypeName)
			.Append(".g.cs")
			.ToString();
	}


	private static string SanitizeNamespaceSegment(string segment)
	{
		if (segment.Length == 0) return "_";

		var builder = new StringBuilder(segment.Length + 1);

		foreach (var character in segment)
		{
			builder.Append(
				char.IsLetterOrDigit(character) || character == '_' ? character : '_'
			);
		}

		if (char.IsDigit(builder[0])) builder.Insert(0, '_');

		var result = builder.ToString();

		return SyntaxFacts.GetKeywordKind(result) == SyntaxKind.None
			? result
			: "@" + result;
	}
}
