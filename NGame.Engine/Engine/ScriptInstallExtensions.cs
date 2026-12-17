using Microsoft.Extensions.Hosting;
using NGame.Prefabs;
using NGame.Scripts;

namespace NGame.Engine;



public static class ScriptInstallExtensions
{
	extension(IHost app)
	{
		// Ignoring warning with pragma because it's a currently unfixed compiler bug
		// See https://github.com/dotnet/roslyn/issues/80024
#pragma warning disable CS8620


		/// <summary>
		/// Registers a script type as a component and adds its update system, so that
		/// its <c>OnUpdate</c> runs.
		/// <para>
		/// The generated registration of an assembly calls this for every script type
		/// that assembly declares. Use <see cref="UseComponentSerializers"/> for types
		/// that are only components.
		/// </para>
		/// </summary>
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
