using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Splat;

namespace NGame.Editor.App.NGameAvalonia;



public class ViewLocator : IDataTemplate
{
	private ViewRegistration? _viewRegistration;

	private ViewRegistration ViewRegistration =>
		_viewRegistration ??=
			Locator.Current.GetService<ViewRegistration>() ??
			throw new InvalidOperationException("ViewRegistration not available from DI!");


	bool IDataTemplate.Match(object? data) =>
		data != null &&
		ViewRegistration.HasViewModel(data.GetType());


	Control ITemplate<object?, Control?>.Build(object? data)
	{
		var viewModelType = data!.GetType();
		return ViewRegistration.GetView(viewModelType);
	}
}
