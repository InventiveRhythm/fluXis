using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.UserInterface.Menus;
using fluXis.Graphics.UserInterface.Menus.Items;
using fluXis.Screens.Edit.Menus.Contexts;
using osu.Framework.Allocation;

namespace fluXis.Screens.Edit.Menus;

public partial class EditorTimingMenuGroup(IReadOnlyDependencyContainer dependencies, TimingMenuContext ctx)
    : FluXisMenuGroup<TimingMenuContext>(dependencies, ctx)
{
    [Resolved]
    private EditorMap editorMap { get; set; }

    [Resolved]
    private EditorClock editorClock { get; set; }

    protected override FluXisMenuItem[] CreateItems() =>
    [
        new MenuExpandItem("Timing", Phosphor.Bold.Clock, new FluXisMenuItem[]
        {
            new MenuActionItem("Set preview point to current time", Phosphor.Bold.Timer, () =>
            {
                editorMap.Playable.PreviewTime
                    = editorMap.RealmMap.Metadata.PreviewTime
                        = (int)editorClock.CurrentTime;
            })
        })
    ];
}
