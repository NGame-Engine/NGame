using System.Windows.Input;
using ReactiveUI;

namespace NGame.Editor.App.Windows.ObjectSelector.State;



public class SelectableObjectState(
	Guid id,
	ICommand chooseObject
) : ReactiveObject
{
	public Guid Id { get; } = id;


	public string Name
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";


	public string KindName
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";


	public string Path
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	} = "";


	public ICommand ChooseObject { get; } = chooseObject;
}
