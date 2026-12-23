using System.Collections.Immutable;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace NGame.Engine.SourceGeneration.Tests;



internal sealed class GeneratorRun
{
	public GeneratorRun(
		string generatedSource,
		ImmutableArray<Diagnostic> diagnostics,
		ImmutableArray<Diagnostic> compilationErrors
	)
	{
		GeneratedSource = generatedSource;
		Diagnostics = diagnostics;
		CompilationErrors = compilationErrors;
	}


	public string GeneratedSource { get; }
	public ImmutableArray<Diagnostic> Diagnostics { get; }
	public ImmutableArray<Diagnostic> CompilationErrors { get; }


	public bool HasDiagnostic(string id) =>
		Diagnostics.Any(x => x.Id == id);


	public Diagnostic? FindDiagnostic(string id) =>
		Diagnostics.FirstOrDefault(x => x.Id == id);
}



internal static class GeneratorTestHost
{
	public const string DefaultAssemblyName = "TestGame";


	private static readonly Lazy<ImmutableArray<MetadataReference>> References =
		new(BuildReferences);


	public static GeneratorRun Run(params string[] sources) =>
		RunForAssembly(DefaultAssemblyName, sources);


	public static GeneratorRun RunForAssembly(string assemblyName, params string[] sources)
	{
		var syntaxTrees = sources
			.Select(source => CSharpSyntaxTree.ParseText(source))
			.ToArray();

		var compilation = CSharpCompilation.Create(
			assemblyName,
			syntaxTrees,
			References.Value,
			new CSharpCompilationOptions(
				OutputKind.DynamicallyLinkedLibrary,
				nullableContextOptions: NullableContextOptions.Enable
			)
		);

		var driver = CSharpGeneratorDriver.Create(
			new IIncrementalGenerator[] { new RegistrationGenerator() }
				.Select(x => x.AsSourceGenerator())
				.ToArray()
		);

		var updatedDriver = driver.RunGeneratorsAndUpdateCompilation(
			compilation,
			out var outputCompilation,
			out _
		);

		var runResult = updatedDriver.GetRunResult();

		var generatedSource = runResult
			.Results
			.SelectMany(x => x.GeneratedSources)
			.FirstOrDefault(x =>
				x.HintName.EndsWith("NGameRegistration.g.cs", StringComparison.Ordinal)
			)
			.SourceText
			?.ToString() ?? "";

		var compilationErrors = outputCompilation
			.GetDiagnostics()
			.Where(x => x.Severity == DiagnosticSeverity.Error)
			.ToImmutableArray();

		return new GeneratorRun(
			generatedSource,
			runResult.Diagnostics,
			compilationErrors
		);
	}


	private static ImmutableArray<MetadataReference> BuildReferences()
	{
		var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		if (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") is string trustedPlatform)
		{
			foreach (var path in trustedPlatform.Split(Path.PathSeparator))
			{
				paths.Add(path);
			}
		}

		Assembly[] assemblies =
		[
			typeof(NGameInstaller).Assembly,
			typeof(Asset).Assembly,
			typeof(IHost).Assembly,
			typeof(IServiceCollection).Assembly,
			typeof(ServiceProviderServiceExtensions)
				.Assembly,
			typeof(JsonSerializer).Assembly,
			typeof(JsonSerializerContext).Assembly,
		];

		foreach (var assembly in assemblies)
		{
			if (!string.IsNullOrEmpty(assembly.Location)) paths.Add(assembly.Location);
		}

		return paths
			.Select(MetadataReference (path) => MetadataReference.CreateFromFile(path))
			.ToImmutableArray();
	}
}
