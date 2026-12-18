using System;
using System.Collections.Generic;
using Avalonia.Controls;

namespace NGame.Editor.App.NGameAvalonia;



public class ViewRegistration(Dictionary<Type, Func<Control?>> viewFactories)
{
	public bool HasViewModel(Type viewModelType) =>
		viewFactories.ContainsKey(viewModelType);


	public Control GetView(Type viewModelType) =>
		viewFactories.TryGetValue(viewModelType, out var createView)
			? createView() ??
			  throw new InvalidOperationException($"Returned null for {viewModelType.Name}!")
			: throw new InvalidOperationException($"No view registered for {viewModelType.Name}");
}
