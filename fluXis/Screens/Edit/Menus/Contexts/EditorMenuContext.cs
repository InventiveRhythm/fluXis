namespace fluXis.Screens.Edit.Menus.Contexts;

public record EditorMenuContext(
    EditMenuContext Edit,
    ViewMenuContext View,
    TimingMenuContext Timing,
    AudioMenuContext Audio
);
