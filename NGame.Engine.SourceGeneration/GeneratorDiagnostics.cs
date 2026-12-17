using Microsoft.CodeAnalysis;

namespace NGame.Engine.SourceGeneration;



internal static class GeneratorDiagnostics
{
	private const string Category = "NGame.Registration";


	public static readonly DiagnosticDescriptor DuplicateDiscriminator = new(
		id: "NG0001",
		title: "Duplicate discriminator",
		messageFormat:
		"Discriminator '{0}' is claimed by both '{1}' and '{2}'",
		category: Category,
		defaultSeverity: DiagnosticSeverity.Error,
		isEnabledByDefault: true
	);


	public static readonly DiagnosticDescriptor GenericTypeNeedsDiscriminator = new(
		id: "NG0002",
		title: "Generic type needs an explicit discriminator",
		messageFormat:
		"'{0}' is generic. Set an explicit Discriminator so the value does not change when the type is renamed.",
		category: Category,
		defaultSeverity: DiagnosticSeverity.Error,
		isEnabledByDefault: true
	);


	public static readonly DiagnosticDescriptor AssetAttributeOnNonAsset = new(
		id: "NG0003",
		title: "AssetAttribute on a type that is not an Asset",
		messageFormat: "'{0}' has [Asset] but does not derive from '{1}'",
		category: Category,
		defaultSeverity: DiagnosticSeverity.Error,
		isEnabledByDefault: true
	);


	public static readonly DiagnosticDescriptor RegistrationNotUsed = new(
		id: "NG0005",
		title: "Generated registration is never called",
		messageFormat:
		"'{0}' declares registrable types, but nothing references '{1}.{2}'. Call it after building the host.",
		category: Category,
		defaultSeverity: DiagnosticSeverity.Warning,
		isEnabledByDefault: true
	);


	public static readonly DiagnosticDescriptor TypeNotAccessible = new(
		id: "NG0006",
		title: "Type is not accessible from this assembly",
		messageFormat:
		"'{0}' is not accessible from this assembly, so it cannot be registered",
		category: Category,
		defaultSeverity: DiagnosticSeverity.Error,
		isEnabledByDefault: true
	);
}
