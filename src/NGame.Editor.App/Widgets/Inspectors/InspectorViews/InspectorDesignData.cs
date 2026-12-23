using NGame.Editor.App.Widgets.Inspectors.CustomEditorViews;

namespace NGame.Editor.App.Widgets.Inspectors.InspectorViews;



public static class InspectorDesignData
{
	public static InspectorViewModel Example { get; } =
		new()
		{
			Title = "NGame.Assets.Example Entity",
			//CanEditTitle = true,
			CustomEditors =
			{
				CustomEditorsDesignData.CheckBoxExample,
				CustomEditorsDesignData.TextEditorExample,
				CustomEditorsDesignData.UnrecognizedExample,
				CustomEditorsDesignData.StackPanelExample,
			},
		};
}
