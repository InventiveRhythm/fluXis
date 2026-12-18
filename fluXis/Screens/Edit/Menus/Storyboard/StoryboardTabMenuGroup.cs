using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.UserInterface.Menus;
using fluXis.Graphics.UserInterface.Menus.Items;
using osu.Framework.Allocation;
using System.Linq;
using fluXis.Screens.Edit.Menus.Contexts;

namespace fluXis.Screens.Edit.Menus.Storyboard;

public partial class StoryboardTabMenuGroup(IReadOnlyDependencyContainer dependencies, EditorMenuContext ctx)
    : FluXisMenuGroup<EditorMenuContext>(dependencies, ctx)
{
    protected override FluXisMenuItem[] CreateItems() =>
    [
        // TODO:
        // Add the rest of the menus after implementing storyboard actions like undo/redo, copy/paste, etc.
        new MenuExpandItem("Edit", Phosphor.Bold.PencilSimple,
        [
            new MenuActionItem("Apply Offset...", Phosphor.Bold.Clock, Ctx.Edit.ApplyOffset),
            new MenuSpacerItem(),
            new MenuActionItem("Editor Keymap...", Phosphor.Bold.Keyboard, Ctx.Edit.ShowKeymap)
        ]),
        new MenuExpandItem("View", Phosphor.Bold.Eye,
        [
            new MenuToggleItem("Compact Sidebar", Phosphor.Bold.ArrowsInLineVertical, Ctx.View.CompactSidebar)
        ]),
        new EditorTimingMenuGroup(Dependencies, Ctx.Timing).Single(),
        new EditorAudioMenuGroup(Dependencies, Ctx.Audio).Single(),
    ];
}
