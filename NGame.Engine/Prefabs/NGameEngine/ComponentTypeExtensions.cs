using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Hosting;
using NGame.Prefabs;
using NGame.Prefabs.Serializers;

#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace NGame.Engine;
#pragma warning restore IDE0130



public static class ComponentTypeExtensions
{
	extension(IHost app)
	{
		// Ignoring warning with pragma because it's a currently unfixed compiler bug
		// See https://github.com/dotnet/roslyn/issues/80024
#pragma warning disable CS8620


		[RequiresUnreferencedCode("Not trimming compatible.")]
		[RequiresDynamicCode("Not trimming compatible.")]
		public IHost UseComponentSerializer<TComponent>() =>
			app.UseComponentSerializers(
				new ComponentTypeDescriptor(
					ComponentSerializer.FromType(typeof(TComponent)),
					typeof(TComponent)
				)
			);


		public IHost UseComponentSerializer<TComponent>(
			JsonTypeInfo<TComponent> typeInfo
		) =>
			app.UseComponentSerializers(
				new ComponentTypeDescriptor(
					ComponentSerializer.FromJsonTypeInfo(typeInfo),
					typeof(TComponent)
				)
			);


#pragma warning restore CS8620
	}
}
