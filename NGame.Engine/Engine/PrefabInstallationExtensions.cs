using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Prefabs;
using NGame.Prefabs.Serializers;


namespace NGame.Engine;



public static class PrefabInstallationExtensions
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


		public IHost UseComponentSerializers(params ComponentTypeDescriptor[] descriptors)
		{
			var componentSerializerCollection =
				app.Services.GetRequiredService<IComponentSerializerCollection>();

			foreach (var descriptor in descriptors)
			{
				componentSerializerCollection.Add(descriptor.Serializer, descriptor.Type);
			}

			return app;
		}
	}
}
