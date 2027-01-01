using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Windows.Input;
using NGame.Editor.App.EditorIcons;
using NGame.Editor.Core.Icons;
using ReactiveUI;

namespace NGame.Editor.App.Windows.Preferences.PreferencesWindows;



public abstract class PreferencesCategoryViewModel(string name) : ReactiveObject
{
	public string Name { get; } = name;

	public abstract void Save();
}



public sealed class IconSetItemViewModel(string name)
{
	public string Name { get; } = name;
}



public sealed class IconSetsPreferencesViewModel : PreferencesCategoryViewModel
{
	private readonly IIconSetsPreferencesRepository _repository;
	private readonly IEditorIconLibrary _iconLibrary;

	public IconSetsPreferencesViewModel(
		IIconSetsPreferencesRepository repository,
		IEditorIconLibrary iconLibrary
	) : base("Icon Sets")
	{
		_repository = repository;
		_iconLibrary = iconLibrary;

		IconSets = new ObservableCollection<IconSetItemViewModel>(
			iconLibrary
				.GetIconSources()
				.Select(x => new IconSetItemViewModel(x))
		);

		SelectedIconSet = IconSets.FirstOrDefault();

		var hasSelection = this
			.WhenAnyValue(x => x.SelectedIconSet)
			.Select(selected => selected != null);

		MoveUpCommand = ReactiveCommand.Create(MoveUp, hasSelection);
		MoveDownCommand = ReactiveCommand.Create(MoveDown, hasSelection);
	}

	public ObservableCollection<IconSetItemViewModel> IconSets { get; }

	public IconSetItemViewModel? SelectedIconSet
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public ICommand MoveUpCommand { get; }
	public ICommand MoveDownCommand { get; }


	public void MoveUp()
	{
		if (SelectedIconSet == null) return;

		var index = IconSets.IndexOf(SelectedIconSet);
		MoveIconSet(index, index - 1);
	}


	public void MoveDown()
	{
		if (SelectedIconSet == null) return;

		var index = IconSets.IndexOf(SelectedIconSet);
		MoveIconSet(index, index + 1);
	}


	public void MoveIconSet(int fromIndex, int toIndex)
	{
		if (fromIndex < 0 || fromIndex >= IconSets.Count) return;
		if (toIndex < 0 || toIndex >= IconSets.Count) return;
		if (fromIndex == toIndex) return;

		IconSets.Move(fromIndex, toIndex);
		SelectedIconSet = IconSets[toIndex];
	}


	public override void Save()
	{
		var order = IconSets.Select(x => x.Name).ToList();

		foreach (var existing in _repository.Load())
		{
			if (order.Contains(existing, StringComparer.OrdinalIgnoreCase)) continue;
			order.Add(existing);
		}

		_repository.Save(order);
		_iconLibrary.SetPreferredSourceOrder(order);
	}
}



public sealed class PreferencesWindowViewModel : ReactiveObject
{
	public PreferencesWindowViewModel(
		IIconSetsPreferencesRepository repository,
		IEditorIconLibrary iconLibrary,
		Action close
	)
	{
		Categories = [new IconSetsPreferencesViewModel(repository, iconLibrary)];
		SelectedCategory = Categories[0];

		SaveCommand = ReactiveCommand.Create(() =>
		{
			foreach (var category in Categories)
			{
				category.Save();
			}

			close();
		});

		CancelCommand = ReactiveCommand.Create(close);
	}

	public IReadOnlyList<PreferencesCategoryViewModel> Categories { get; }

	public PreferencesCategoryViewModel? SelectedCategory
	{
		get;
		set => this.RaiseAndSetIfChanged(ref field, value);
	}

	public ICommand SaveCommand { get; }
	public ICommand CancelCommand { get; }
}
