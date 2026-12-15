using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Hosting;
using NGame.Scripts;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class ScriptComponentTypeExtensions
{
	extension(IHost app)
	{
		[RequiresUnreferencedCode("Not trimming compatible.")]
		[RequiresDynamicCode("Not trimming compatible.")]
		public IHost UseScripts<TScript>() where TScript : Script =>
			app
				.UseComponentSerializer<TScript>()
				.UseSystem<IScriptSystem<TScript>, TScript>();


		public IHost UseScripts<TScript>(JsonTypeInfo<TScript> typeInfo)
			where TScript : Script =>
			app
				.UseComponentSerializer(typeInfo)
				.UseSystem<IScriptSystem<TScript>, TScript>();


		// Ignoring warning with pragma because it's a currently unfixed compiler bug
		// See https://github.com/dotnet/roslyn/issues/80024
#pragma warning disable CS8620


		public IHost UseScripts<TScript>(
			ComponentTypeDescriptor componentTypeDescriptor
		)
			where TScript : Script =>
			app
				.UseComponentSerializers(componentTypeDescriptor)
				.UseSystem<IScriptSystem<TScript>, TScript>();


#pragma warning restore CS8620
	}
}
