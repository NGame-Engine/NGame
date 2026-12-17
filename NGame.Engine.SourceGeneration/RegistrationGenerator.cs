using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace NGame.Engine.SourceGeneration;



[Generator(LanguageNames.CSharp)]
public sealed class RegistrationGenerator : IIncrementalGenerator
{
	public void Initialize(IncrementalGeneratorInitializationContext context)
	{
		var contexts = context
			.SyntaxProvider
			.ForAttributeWithMetadataName(
				"System.Text.Json.Serialization.JsonSerializableAttribute",
				static (node, _) => node is ClassDeclarationSyntax,
				static (attributeContext, ct) => Analyze(attributeContext, ct)
			)
			.Where(static model => model.HasValue)
			.Select(static (model, _) => model!.Value);

		var callSite = context
			.SyntaxProvider
			.CreateSyntaxProvider(
				static (node, _) => IsGeneratedTypesCall(node),
				static (_, _) => true
			)
			.Collect()
			.Select(static (calls, _) => !calls.IsEmpty);

		var assemblyName = context
			.CompilationProvider
			.Select(static (compilation, _) => compilation.AssemblyName);

		var input = contexts
			.Collect()
			.Combine(callSite)
			.Combine(assemblyName);

		context.RegisterSourceOutput(
			input,
			static (production, value) =>
			{
				var ((models, hasCallSite), name) = value;
				SourceEmitter.Emit(production, models, hasCallSite, name);
			}
		);
	}


	private static bool IsGeneratedTypesCall(SyntaxNode node)
	{
		if (node is not InvocationExpressionSyntax invocation) return false;

		if (invocation.Expression is not MemberAccessExpressionSyntax memberAccess) return false;

		if (memberAccess.Name.Identifier.Text != GeneratedNames.MethodName) return false;

		return GetRightmostIdentifier(memberAccess.Expression) == GeneratedNames.TypeName;
	}


	private static string GetRightmostIdentifier(SyntaxNode node) =>
		node switch
		{
			IdentifierNameSyntax identifier => identifier.Identifier.Text,
			MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.Text,
			AliasQualifiedNameSyntax aliasQualified => aliasQualified.Name.Identifier.Text,
			_ => ""
		};


	private static ContextModel? Analyze(
		GeneratorAttributeSyntaxContext context,
		CancellationToken cancellationToken
	)
	{
		var compilation = context.SemanticModel.Compilation;

		var assetSymbol = compilation.GetTypeByMetadataName("NGame.Engine.Asset");
		if (assetSymbol is null) return null;

		var serializerContextSymbol =
			compilation.GetTypeByMetadataName(
				"System.Text.Json.Serialization.JsonSerializerContext"
			);

		if (serializerContextSymbol is null) return null;
		if (context.TargetSymbol is not INamedTypeSymbol contextType) return null;
		if (!DerivesFrom(contextType, serializerContextSymbol)) return null;

		var scriptSymbol = compilation.GetTypeByMetadataName("NGame.Engine.Script");
		var prefabSymbol = compilation.GetTypeByMetadataName("NGame.Engine.Prefab");
		var assetAttributeSymbol =
			compilation.GetTypeByMetadataName("NGame.Engine.AssetAttribute");
		var componentAttributeSymbol =
			compilation.GetTypeByMetadataName("NGame.Engine.ComponentAttribute");

		var registrations = ImmutableArray.CreateBuilder<TypeRegistration>();
		var diagnostics = ImmutableArray.CreateBuilder<DiagnosticInfo>();

		foreach (var attribute in context.Attributes)
		{
			cancellationToken.ThrowIfCancellationRequested();

			if (attribute.ApplicationSyntaxReference is null) continue;
			if (attribute.ConstructorArguments.Length == 0) continue;

			if (attribute.ConstructorArguments[0].Value is not INamedTypeSymbol type) continue;

			var location = attribute
				.ApplicationSyntaxReference
				.GetSyntax(cancellationToken)
				.GetLocation();

			Classify(
				compilation,
				type,
				location,
				assetSymbol,
				scriptSymbol,
				prefabSymbol,
				assetAttributeSymbol,
				componentAttributeSymbol,
				registrations,
				diagnostics
			);
		}

		return new ContextModel(
			new EquatableArray<TypeRegistration>(registrations.ToImmutable()),
			new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable())
		);
	}


	private static void Classify(
		Compilation compilation,
		INamedTypeSymbol type,
		Location location,
		INamedTypeSymbol assetSymbol,
		INamedTypeSymbol? scriptSymbol,
		INamedTypeSymbol? prefabSymbol,
		INamedTypeSymbol? assetAttributeSymbol,
		INamedTypeSymbol? componentAttributeSymbol,
		ImmutableArray<TypeRegistration>.Builder registrations,
		ImmutableArray<DiagnosticInfo>.Builder diagnostics
	)
	{
		if (type.TypeKind != TypeKind.Class && type.TypeKind != TypeKind.Struct) return;
		if (type.IsAbstract || type.IsStatic) return;
		if (type.IsUnboundGenericType) return;

		if (SymbolEqualityComparer.Default.Equals(type, prefabSymbol)) return;

		var componentAttribute = FindAttribute(type, componentAttributeSymbol);
		var assetAttribute = FindAttribute(type, assetAttributeSymbol);

		var isAsset = DerivesFrom(type, assetSymbol);
		var isScript = scriptSymbol is not null && DerivesFrom(type, scriptSymbol);

		if (!isAsset && !isScript && componentAttribute is null && assetAttribute is null)
		{
			return;
		}

		if (IsGeneric(type))
		{
			diagnostics.Add(
				Create(
					GeneratorDiagnostics.GenericTypeNeedsDiscriminator,
					location,
					type.ToDisplayString()
				)
			);

			return;
		}

		if (!compilation.IsSymbolAccessibleWithin(type, compilation.Assembly))
		{
			diagnostics.Add(
				Create(
					GeneratorDiagnostics.TypeNotAccessible,
					location,
					type.ToDisplayString()
				)
			);

			return;
		}

		RegistrationKind kind;
		INamedTypeSymbol? discriminatorAttributeSymbol;

		if (isAsset)
		{
			kind = RegistrationKind.Asset;
			discriminatorAttributeSymbol = assetAttributeSymbol;
		}
		else if (isScript)
		{
			kind = RegistrationKind.Script;
			discriminatorAttributeSymbol = componentAttributeSymbol;
		}
		else if (componentAttribute is not null)
		{
			kind = RegistrationKind.Component;
			discriminatorAttributeSymbol = componentAttributeSymbol;
		}
		else
		{
			diagnostics.Add(
				Create(
					GeneratorDiagnostics.AssetAttributeOnNonAsset,
					location,
					type.ToDisplayString(),
					assetSymbol.ToDisplayString()
				)
			);

			return;
		}

		var discriminatorAttribute =
			FindAttribute(type, discriminatorAttributeSymbol);

		var discriminator =
			ReadStringArgument(discriminatorAttribute, "Discriminator")
			?? GetRuntimeFullName(type);

		var name = ReadStringArgument(discriminatorAttribute, "Name") ?? type.Name;

		registrations.Add(
			new TypeRegistration(
				type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
				discriminator,
				name,
				kind,
				location.GetLineSpan().Path,
				location.SourceSpan,
				location.GetLineSpan().Span
			)
		);
	}


	private static bool DerivesFrom(INamedTypeSymbol? type, INamedTypeSymbol baseSymbol)
	{
		for (var current = type?.BaseType; current is not null; current = current.BaseType)
		{
			if (SymbolEqualityComparer.Default.Equals(current, baseSymbol)) return true;
		}

		return false;
	}


	private static bool IsGeneric(INamedTypeSymbol type)
	{
		for (var current = type; current is not null; current = current.ContainingType)
		{
			if (current.IsGenericType) return true;
		}

		return false;
	}


	private static AttributeData? FindAttribute(
		INamedTypeSymbol type,
		INamedTypeSymbol? attributeSymbol
	)
	{
		if (attributeSymbol is null) return null;

		foreach (var attribute in type.GetAttributes())
		{
			if (SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, attributeSymbol))
			{
				return attribute;
			}
		}

		return null;
	}


	private static string? ReadStringArgument(AttributeData? attribute, string name)
	{
		if (attribute is null) return null;

		foreach (var argument in attribute.NamedArguments)
		{
			if (argument.Key != name) continue;

			return argument.Value.Value as string;
		}

		return null;
	}


	private static string GetRuntimeFullName(INamedTypeSymbol type)
	{
		var names = ImmutableArray.CreateBuilder<string>();

		for (var current = type; current is not null; current = current.ContainingType)
		{
			names.Insert(0, current.Name);
		}

		var nested = string.Join("+", names.ToImmutable());
		var containingNamespace = type.ContainingNamespace;

		if (containingNamespace is null || containingNamespace.IsGlobalNamespace) return nested;

		return containingNamespace.ToDisplayString() + "." + nested;
	}


	private static DiagnosticInfo Create(
		DiagnosticDescriptor descriptor,
		Location location,
		string? argument0 = null,
		string? argument1 = null
	)
	{
		var lineSpan = location.GetLineSpan();

		return new DiagnosticInfo(
			descriptor,
			argument0,
			argument1,
			lineSpan.Path,
			location.SourceSpan,
			lineSpan.Span
		);
	}
}
