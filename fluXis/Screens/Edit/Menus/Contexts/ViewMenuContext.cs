using System;
using osu.Framework.Bindables;

namespace fluXis.Screens.Edit.Menus.Contexts;

public record ViewMenuContext(
    Bindable<float> BackgroundDim,
    Bindable<float> BackgroundBlur,
    Bindable<float> WaveformOpacity,
    Bindable<bool> ApplyZoomToPreview,
    Bindable<bool> CompactSidebar,
    Bindable<bool> ShowPlayfieldIndices,
    bool ShowModViewToggle,
    Action ToggleModView,
    Func<bool> IsModViewActive
);
