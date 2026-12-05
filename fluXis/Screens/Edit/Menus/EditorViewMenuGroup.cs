using System;
using System.Collections.Generic;
using System.Linq;
using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.UserInterface.Menus;
using fluXis.Graphics.UserInterface.Menus.Items;
using fluXis.Screens.Edit.Menus.Contexts;
using osu.Framework.Allocation;
using osu.Framework.Bindables;

namespace fluXis.Screens.Edit.Menus;

public partial class EditorViewMenuGroup(IReadOnlyDependencyContainer dependencies, ViewMenuContext ctx)
    : FluXisMenuGroup<ViewMenuContext>(dependencies, ctx)
{
    protected override FluXisMenuItem[] CreateItems() =>
    [
        new MenuExpandItem("View", Phosphor.Bold.Eye, buildViewItems(Ctx))
    ];

    private static FluXisMenuItem[] buildViewItems(ViewMenuContext ctx)
    {
        var list = new List<FluXisMenuItem>
        {
            new MenuExpandItem("Background Dim", Phosphor.Bold.Image, createPercentItems(ctx.BackgroundDim)),
            new MenuExpandItem("Background Blur", Phosphor.Bold.Aperture, createPercentItems(ctx.BackgroundBlur)),
            new MenuSpacerItem(),
            new MenuExpandItem("Waveform opacity", Phosphor.Bold.Waveform, createPercentItems(ctx.WaveformOpacity)),
            new MenuSpacerItem(),
            new MenuToggleItem("Apply Zoom to Preview", Phosphor.Bold.MagnifyingGlass, ctx.ApplyZoomToPreview),
            new MenuToggleItem("Compact Sidebar", Phosphor.Bold.ArrowsInLineVertical, ctx.CompactSidebar),
            new MenuToggleItem("Show Playfield Indices", Phosphor.Bold.ListNumbers, ctx.ShowPlayfieldIndices),
        };

        if (ctx.ShowModViewToggle)
            list.Add(new MenuToggleItem("Toggle ModView", Phosphor.Bold.PencilSimple, ctx.ToggleModView, ctx.IsModViewActive));

        return list.ToArray();
    }

    private static FluXisMenuItem[] createPercentItems(Bindable<float> bindable)
    {
        float[] values = { 0, .2f, .4f, .6f, .8f, 1 };
        return values
               .Select(x => new MenuToggleItem(
                   $"{x * 100:0}%",
                   Phosphor.Bold.Percent,
                   () => bindable.Value = x,
                   () => Math.Abs(bindable.Value - x) < .01f
               ))
               .ToArray<FluXisMenuItem>();
    }
}
