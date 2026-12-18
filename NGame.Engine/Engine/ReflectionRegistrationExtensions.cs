using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Extensions.Hosting;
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
	private const string TrimmingMessage =
		"Reflection registration is not compatible with trimming or native AOT. " +
		"Declare the types in a JsonSerializerContext and call the generated " +
		"UseAOTNGameTypesInThisAssembly instead.";


	extension(IHost app)
	{
		/// <summary>
		/// Registers every asset, component and script type of the entry assembly.
		/// </summary>
		[RequiresUnreferencedCode(TrimmingMessage)]
		[RequiresDynamicCode(TrimmingMessage)]
		public IHost UseNGameTypesInThisAssembly() =>
			app.UseNGameTypesInThisAssembly(
				Assembly.GetEntryAssembly()
				?? throw new InvalidOperationException(
					"There is no entry assembly. Pass the assembly explicitly."
				)
			);


		/// <summary>
		/// Registers a single asset type by resolving its serializer at runtime.
		/// </summary>
		[RequiresUnreferencedCode(TrimmingMessage)]
		[RequiresDynamicCode(TrimmingMessage)]
		public IHost UseAsset<TAsset>() where TAsset : Asset =>
			app.UseAssetSerializers(
				new AssetTypeDescriptor[]
				{
					new(
						AssetSerializer.FromType(typeof(TAsset)),
						typeof(TAsset),
						AssetAttribute.GetDiscriminator(typeof(TAsset)),
						AssetAttribute.GetName(typeof(TAsset))
					)
				}
			);


		/// <summary>
		/// Registers a single component type by resolving its serializer at runtime.
		/// </summary>
		[RequiresUnreferencedCode(TrimmingMessage)]
		[RequiresDynamicCode(TrimmingMessage)]
		public IHost UseComponent<TComponent>() =>
			app.UseComponentSerializers(
				new ComponentTypeDescriptor[]
				{
					new(
						ComponentSerializer.FromType(typeof(TComponent)),
						typeof(TComponent),
						ComponentAttribute.GetDiscriminator(typeof(TComponent)),
						ComponentAttribute.GetName(typeof(TComponent))
					)
				}
			);


		/// <summary>
		/// Registers a single script type and its update system, resolving its
		/// serializer at runtime.
		/// </summary>
		[RequiresUnreferencedCode(TrimmingMessage)]
		[RequiresDynamicCode(TrimmingMessage)]
		public IHost UseScripts<TScript>() where TScript : Script =>
			app.UseScripts<TScript>(CreateComponentDescriptor(typeof(TScript)));


		/// <summary>
		/// Registers every asset, component and script type of
		/// <paramref name="assembly"/>.
		/// </summary>
		[RequiresUnreferencedCode(TrimmingMessage)]
		[RequiresDynamicCode(TrimmingMessage)]
		public IHost UseNGameTypesInThisAssembly(Assembly assembly)
		{
			var types = assembly.GetTypes();

			var registerScript = typeof(ReflectionRegistrationExtensions).GetMethod(
				nameof(RegisterScript),
				BindingFlags.NonPublic | BindingFlags.Static
			)!;

			app.UseAssetSerializers(
				types
					.Where(IsAssetType)
					.Select(type =>
						new AssetTypeDescriptor(
							AssetSerializer.FromType(type),
							type,
							AssetAttribute.GetDiscriminator(type),
							AssetAttribute.GetName(type)
						)
					)
					.ToArray()
			);

			app.UseComponentSerializers(
				types
					.Where(IsComponentType)
					.Select(CreateComponentDescriptor)
					.ToArray()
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


	[RequiresUnreferencedCode(TrimmingMessage)]
	[RequiresDynamicCode(TrimmingMessage)]
	private static ComponentTypeDescriptor CreateComponentDescriptor(Type type) =>
		new(
			ComponentSerializer.FromType(type),
			type,
			ComponentAttribute.GetDiscriminator(type),
			ComponentAttribute.GetName(type)
		);


	[RequiresUnreferencedCode(TrimmingMessage)]
	[RequiresDynamicCode(TrimmingMessage)]
	private static void RegisterScript<TScript>(
		IHost app,
		ComponentTypeDescriptor descriptor
	) where TScript : Script => app.UseScripts<TScript>(descriptor);
}
