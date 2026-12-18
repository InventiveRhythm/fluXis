using fluXis.Graphics.UserInterface.Menus;
using fluXis.Screens.Edit.Menus.Contexts;
using osu.Framework.Allocation;

namespace fluXis.Screens.Edit.Menus.Charting;

public partial class ChartingTabMenuGroup(IReadOnlyDependencyContainer dependencies, EditorMenuContext ctx)
    : FluXisMenuGroup<EditorMenuContext>(dependencies, ctx)
{
    protected override FluXisMenuItem[] CreateItems() =>
    [
        .. new EditorEditMenuGroup(Dependencies, Ctx.Edit),
        .. new EditorViewMenuGroup(Dependencies, Ctx.View),
        .. new EditorTimingMenuGroup(Dependencies, Ctx.Timing),
        .. new EditorAudioMenuGroup(Dependencies, Ctx.Audio),
    ];
}
