using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Aot;
using NGame.Ecs.Worlds;
using NGame.Prefabs;
using NGame.Prefabs.Serializers;

namespace NGame.Engine;



public static class PrefabInstallationExtensions
{
	extension(IHost app)
	{
		/// <summary>
		/// Registers a single component type by resolving its serializer at runtime.
		/// </summary>
		[RequiresUnreferencedCode(Messages.Trimming)]
		[RequiresDynamicCode(Messages.Trimming)]
		public IHost UseComponent<TComponent>() =>
			app.UseComponentSerializers(
				new ComponentTypeDescriptor[]
				{
					new(
						ComponentSerializer.FromType(typeof(TComponent)),
						typeof(TComponent),
						ComponentAttribute.GetDiscriminator(typeof(TComponent)),
						ComponentAttribute.GetName(typeof(TComponent)),
						ComponentArrayFactory.For<TComponent>()
					)
				}
			);


		/// <summary>
		/// Registers component types, so that a prefab's <c>$type</c> discriminator
		/// can be resolved to a serializer, and so that their components can be
		/// stored in a chunk.
		/// <para>
		/// The generated registration of an assembly calls this with the descriptors
		/// of the components that assembly declares. Call it directly only for a
		/// component type that must be registered outside of that.
		/// </para>
		/// </summary>
		public IHost UseComponentSerializers(
			params IEnumerable<ComponentTypeDescriptor> descriptors)
		{
			var componentSerializerCollection =
				app.Services.GetRequiredService<IComponentSerializerCollection>();

			var componentTypeRegistry =
				app.Services.GetRequiredService<ComponentTypeRegistry>();

			foreach (var descriptor in descriptors)
			{
				componentSerializerCollection.Add(descriptor);
				componentTypeRegistry.Add(descriptor.Type, descriptor.CreateArray);
			}

			return app;
		}
	}
}
