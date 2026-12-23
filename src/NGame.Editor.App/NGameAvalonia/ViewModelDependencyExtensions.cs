using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using JetBrains.Annotations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReactiveUI;

namespace NGame.Editor.App.NGameAvalonia;



public static class ViewModelDependencyExtensions
{
	extension(IHostApplicationBuilder builder)
	{
		public IHostApplicationBuilder AddViewModelDependencies()
		{
			builder.Services.AddSingleton(services =>
			{
				var viewConnections =
					services
						.GetServices<IViewConnection>()
						.ToDictionary(
							x => x.ViewModelType,
							x => x.GetViewType
						);


				return new ViewRegistration(viewConnections);
			});

			return builder;
		}


		public IHostApplicationBuilder AddView<
			[DynamicallyAccessedMembers(
				 DynamicallyAccessedMemberTypes.PublicConstructors),
			 MeansImplicitUse(
				 ImplicitUseKindFlags.InstantiatedNoFixedConstructorSignature)]
			TView, TViewModel>()
			where TView : Control
			where TViewModel : ReactiveObject
		{
			builder.Services.AddTransient<TView>();
			return builder.RegisterView<TView, TViewModel>();
		}


		public IHostApplicationBuilder RegisterView<TView, TViewModel>()
			where TView : Control
			where TViewModel : ReactiveObject
		{
			var viewType = typeof(TView);
			builder.Services.AddSingleton<IViewConnection>(services =>
				new ViewConnection<TViewModel>(() =>
					(Control?)services.GetService(viewType)
				)
			);

			return builder;
		}
	}



	private interface IViewConnection
	{
		Type ViewModelType { get; }
		Func<Control?> GetViewType { get; }
	}



	private class ViewConnection<TViewModel>(
		Func<Control?> getViewType
	) : IViewConnection
		where TViewModel : ReactiveObject
	{
		public Type ViewModelType { get; } = typeof(TViewModel);
		public Func<Control?> GetViewType { get; } = getViewType;
	}
}
