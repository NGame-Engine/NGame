using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Extensions.Hosting;
using NGame.Aot;
using NGame.Assets;
using NGame.Prefabs;
using NGame.Prefabs.Serializers;

namespace NGame.Engine;



/// <summary>
/// The easy layer of type registration. It finds the asset, component and script
/// types of an assembly at runtime, so a project needs no declarations at all.
/// <para>
/// Not compatible with trimming or native AOT. For those, declare the types in a
/// <see cref="System.Text.Json.Serialization.JsonSerializerContext"/> and call the
/// generated <c>UseAOTNGameTypesInThisAssembly</c> instead.
/// </para>
/// </summary>
public static class ReflectionRegistrationExtensions
{
	extension(IHost app)
	{
		/// <summary>
		/// Registers every asset, component and script type of
		/// <paramref name="assembly"/>.
		/// </summary>
		[RequiresUnreferencedCode(Messages.Trimming)]
		[RequiresDynamicCode(Messages.Trimming)]
		public IHost UseNGameTypesInThisAssembly(Assembly assembly)
		{
			var types = assembly.GetTypes();

			var registerScript = typeof(ReflectionRegistrationExtensions).GetMethod(
				nameof(RegisterScript),
				BindingFlags.NonPublic | BindingFlags.Static
			)!;

			app.UseAssetSerializers(
				[
					.. types
						.Where(IsAssetType)
						.Select(type =>
							new AssetTypeDescriptor(
								AssetSerializer.FromType(type),
								type,
								AssetAttribute.GetDiscriminator(type),
								AssetAttribute.GetName(type)
							)
						)
				]
			);

			app.UseComponentSerializers(
				types
					.Where(IsComponentType)
					.Select(CreateComponentDescriptor)
			);

			foreach (var scriptType in types.Where(IsScriptType))
			{
				registerScript
					.MakeGenericMethod(scriptType)
					.Invoke(null, [app, CreateComponentDescriptor(scriptType)]);
			}

			return app;
		}
	}


	[RequiresUnreferencedCode(Messages.Trimming)]
	[RequiresDynamicCode(Messages.Trimming)]
	private static ComponentTypeDescriptor CreateComponentDescriptor(Type type) =>
		new(
			ComponentSerializer.FromType(type),
			type,
			ComponentAttribute.GetDiscriminator(type),
			ComponentAttribute.GetName(type),
			ComponentArrayFactory.For(type)
		);

	private static bool IsAssetType(Type type) =>
		type != typeof(Prefab) &&
		!type.IsAbstract &&
		typeof(Asset).IsAssignableFrom(type);


	private static bool IsScriptType(Type type) =>
		!type.IsAbstract &&
		typeof(Script).IsAssignableFrom(type);


	private static bool IsComponentType(Type type) =>
		!type.IsAbstract &&
		!typeof(Script).IsAssignableFrom(type) &&
		type.GetCustomAttribute<ComponentAttribute>() is not null;


	[RequiresUnreferencedCode(Messages.Trimming)]
	[RequiresDynamicCode(Messages.Trimming)]
	private static void RegisterScript<TScript>(
		IHost app,
		ComponentTypeDescriptor descriptor
	) where TScript : Script => app.UseScripts<TScript>(descriptor);
}
