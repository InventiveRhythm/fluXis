using System;

namespace fluXis.Screens.Edit.Menus.Contexts;

public record EditMenuContext(
    Action Undo,
    Action Redo,
    Func<bool> CanUndo,
    Func<bool> CanRedo,
    Action Copy,
    Action Cut,
    Action Paste,
    Action ApplyOffset,
    Action FlipSelection,
    Action ShuffleSelection,
    Action ApplyGroupToSelection,
    Action ReSnapAll,
    Action SelectAll,
    Action DeleteSelected,
    Action ShowKeymap,
    Func<bool> HasSelection,
    Func<bool> SelectedAny
);
