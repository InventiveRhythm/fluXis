using System;

namespace fluXis.Screens.Edit.Menus.Contexts;

public record AudioMenuContext(
    Action ToggleLowPass,
    Func<bool> IsLowPassEnabled,
    Action ToggleHighPass,
    Func<bool> IsHighPassEnabled
);
