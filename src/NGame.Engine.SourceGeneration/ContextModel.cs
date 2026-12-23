using System.Collections;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace NGame.Engine.SourceGeneration;



internal enum RegistrationKind
{
	Asset,
	Component,
	Script,
}



internal readonly struct EquatableArray<T>(ImmutableArray<T> items)
	: IEquatable<EquatableArray<T>>, IEnumerable<T>
	where T : IEquatable<T>
{
	public static readonly EquatableArray<T> Empty =
		new(ImmutableArray<T>.Empty);


	public ImmutableArray<T> Items =>
		items.IsDefault ? ImmutableArray<T>.Empty : items;


	public int Length => Items.Length;


	public bool Equals(EquatableArray<T> other)
	{
		if (Items.Length != other.Items.Length) return false;

		for (var i = 0; i < Items.Length; i++)
		{
			if (!Items[i].Equals(other.Items[i])) return false;
		}

		return true;
	}


	public override bool Equals(object? obj) =>
		obj is EquatableArray<T> other && Equals(other);


	public override int GetHashCode()
	{
		unchecked
		{
			var hash = 17;

			foreach (var item in Items)
			{
				hash = (hash * 31) + item.GetHashCode();
			}

			return hash;
		}
	}


	public IEnumerator<T> GetEnumerator() =>
		((IEnumerable<T>)Items).GetEnumerator();


	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}



internal readonly struct TypeRegistration(
	string typeName,
	string discriminator,
	string name,
	RegistrationKind kind,
	string filePath,
	TextSpan span,
	LinePositionSpan lineSpan
)
	: IEquatable<TypeRegistration>
{
	public string TypeName { get; } = typeName;
	public string Discriminator { get; } = discriminator;
	public string Name { get; } = name;
	public RegistrationKind Kind { get; } = kind;
	public string FilePath { get; } = filePath;
	public TextSpan Span { get; } = span;
	public LinePositionSpan LineSpan { get; } = lineSpan;


	public Location GetLocation() => Location.Create(FilePath, Span, LineSpan);


	public bool Equals(TypeRegistration other) =>
		TypeName == other.TypeName &&
		Discriminator == other.Discriminator &&
		Name == other.Name &&
		Kind == other.Kind &&
		FilePath == other.FilePath &&
		Span == other.Span;


	public override bool Equals(object? obj) =>
		obj is TypeRegistration other && Equals(other);


	public override int GetHashCode()
	{
		unchecked
		{
			var hash = TypeName.GetHashCode();
			hash = (hash * 397) ^ Discriminator.GetHashCode();
			hash = (hash * 397) ^ Name.GetHashCode();
			hash = (hash * 397) ^ (int)Kind;
			hash = (hash * 397) ^ FilePath.GetHashCode();
			hash = (hash * 397) ^ Span.GetHashCode();
			return hash;
		}
	}
}



internal readonly struct DiagnosticInfo(
	DiagnosticDescriptor descriptor,
	string? argument0,
	string? argument1,
	string filePath,
	TextSpan span,
	LinePositionSpan lineSpan
)
	: IEquatable<DiagnosticInfo>
{
	public DiagnosticDescriptor Descriptor { get; } = descriptor;
	public string? Argument0 { get; } = argument0;
	public string? Argument1 { get; } = argument1;
	public string FilePath { get; } = filePath;
	public TextSpan Span { get; } = span;
	public LinePositionSpan LineSpan { get; } = lineSpan;


	public Diagnostic ToDiagnostic()
	{
		var location = Location.Create(FilePath, Span, LineSpan);

		if (Argument0 is null) return Diagnostic.Create(Descriptor, location);
		if (Argument1 is null) return Diagnostic.Create(Descriptor, location, Argument0);

		return Diagnostic.Create(Descriptor, location, Argument0, Argument1);
	}


	public bool Equals(DiagnosticInfo other) =>
		ReferenceEquals(Descriptor, other.Descriptor) &&
		Argument0 == other.Argument0 &&
		Argument1 == other.Argument1 &&
		FilePath == other.FilePath &&
		Span == other.Span;


	public override bool Equals(object? obj) =>
		obj is DiagnosticInfo other && Equals(other);


	public override int GetHashCode()
	{
		unchecked
		{
			var hash = Descriptor.Id.GetHashCode();
			hash = (hash * 397) ^ (Argument0?.GetHashCode() ?? 0);
			hash = (hash * 397) ^ (Argument1?.GetHashCode() ?? 0);
			hash = (hash * 397) ^ FilePath.GetHashCode();
			hash = (hash * 397) ^ Span.GetHashCode();
			return hash;
		}
	}
}



internal readonly struct ContextModel(
	EquatableArray<TypeRegistration> registrations,
	EquatableArray<DiagnosticInfo> diagnostics
)
	: IEquatable<ContextModel>
{
	public EquatableArray<TypeRegistration> Registrations { get; } = registrations;
	public EquatableArray<DiagnosticInfo> Diagnostics { get; } = diagnostics;


	public bool Equals(ContextModel other) =>
		Registrations.Equals(other.Registrations) &&
		Diagnostics.Equals(other.Diagnostics);


	public override bool Equals(object? obj) =>
		obj is ContextModel other && Equals(other);


	public override int GetHashCode() =>
		(Registrations.GetHashCode() * 397) ^ Diagnostics.GetHashCode();
}
