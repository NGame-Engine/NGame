# NGame.Plugin.ImGui.NET

ImGui.NET plugin for NGame. Add it with `AddImGuiNET()` and `UseImGuiNET()`,
place an `ImGuiRenderer` component on an entity, and subscribe to
`ImGuiUI.Draw` with your ImGui calls.

The plugin depends only on the engine rendering and input contracts, so it runs
on any platform that implements them.
