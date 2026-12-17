using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NGame.Prefabs;
using NGame.Prefabs.Serializers;

namespace NGame.Engine;



public static class PrefabInstallationExtensions
{
	extension(IHost app)
	{
		/// <summary>
		/// Registers component types, so that a prefab's <c>$type</c> discriminator
		/// can be resolved to a serializer.
		/// <para>
		/// The generated registration of an assembly calls this with the descriptors
		/// of the components that assembly declares. Call it directly only for a
		/// component type that must be registered outside of that.
		/// </para>
		/// </summary>
		public IHost UseComponentSerializers(params ComponentTypeDescriptor[] descriptors)
		{
			var componentSerializerCollection =
				app.Services.GetRequiredService<IComponentSerializerCollection>();

			foreach (var descriptor in descriptors)
			{
				componentSerializerCollection.Add(descriptor);
			}

			return app;
		}
	}
}
