using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using NGame.Serialization;

namespace NGame.Editor.Core.Tests;



/// <summary>
/// The value formats the engine contributes, composed the way the editor
/// composes them, so tests exercise the production path.
/// </summary>
internal static class TestEngine
{
	public static JsonSerializerOptions JsonOptions { get; } = Create();


	private static JsonSerializerOptions Create()
	{
		var options = new JsonSerializerOptions();

		foreach (var contribution in FindContributions())
		{
			foreach (var converter in contribution.Converters)
			{
				options.Converters.Add(converter);
			}

			foreach (var resolver in contribution.Resolvers)
			{
				options.TypeInfoResolverChain.Add(resolver);
			}
		}

		options.TypeInfoResolverChain.Add(new DefaultJsonTypeInfoResolver());

		return options;
	}


	private static IEnumerable<INGameSerializationContribution> FindContributions() =>
		typeof(NGame.Engine.NGameInstaller).Assembly
			.GetTypes()
			.Where(type =>
				!type.IsAbstract &&
				!type.IsInterface &&
				typeof(INGameSerializationContribution).IsAssignableFrom(type)
			)
			.Select(type => Activator.CreateInstance(type, nonPublic: true))
			.OfType<INGameSerializationContribution>();
}
