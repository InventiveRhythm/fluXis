using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.UserInterface.Menus;
using fluXis.Graphics.UserInterface.Menus.Items;
using fluXis.Screens.Edit.Menus.Contexts;
using osu.Framework.Allocation;

namespace fluXis.Screens.Edit.Menus;

public partial class EditorAudioMenuGroup(IReadOnlyDependencyContainer dependencies, AudioMenuContext ctx)
    : FluXisMenuGroup<AudioMenuContext>(dependencies, ctx)
{
    protected override FluXisMenuItem[] CreateItems() =>
    [
        new MenuExpandItem("Audio", Phosphor.Bold.SpeakerHigh, new FluXisMenuItem[]
        {
            new MenuToggleItem("Enable Low Pass filter", Phosphor.Bold.CaretDown, Ctx.ToggleLowPass, Ctx.IsLowPassEnabled),
            new MenuToggleItem("Enable High Pass filter", Phosphor.Bold.CaretUp, Ctx.ToggleHighPass, Ctx.IsHighPassEnabled)
        })
    ];
}
