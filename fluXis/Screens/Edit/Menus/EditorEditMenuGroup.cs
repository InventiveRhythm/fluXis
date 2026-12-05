using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.UserInterface.Menus;
using fluXis.Graphics.UserInterface.Menus.Items;
using fluXis.Screens.Edit.Menus.Contexts;
using osu.Framework.Allocation;

namespace fluXis.Screens.Edit.Menus;

public partial class EditorEditMenuGroup(IReadOnlyDependencyContainer dependencies, EditMenuContext ctx)
    : FluXisMenuGroup<EditMenuContext>(dependencies, ctx)
{
    protected override FluXisMenuItem[] CreateItems() =>
    [
        new MenuExpandItem("Edit", Phosphor.Bold.PencilSimple, new FluXisMenuItem[]
        {
            new MenuActionItem("Undo", Phosphor.Bold.ArrowCounterClockwise, Ctx.Undo) { IsEnabled = Ctx.CanUndo },
            new MenuActionItem("Redo", Phosphor.Bold.ArrowClockwise, Ctx.Redo) { IsEnabled = Ctx.CanRedo },
            new MenuSpacerItem(),
            new MenuActionItem("Copy", Phosphor.Bold.Copy, Ctx.Copy) { IsEnabled = Ctx.HasSelection },
            new MenuActionItem("Cut", Phosphor.Bold.Scissors, Ctx.Cut) { IsEnabled = Ctx.HasSelection },
            new MenuActionItem("Paste", Phosphor.Bold.Clipboard, Ctx.Paste),
            new MenuSpacerItem(),
            new MenuActionItem("Apply Offset...", Phosphor.Bold.Clock, Ctx.ApplyOffset),
            new MenuActionItem("Flip Selection", Phosphor.Bold.ArrowsHorizontal, Ctx.FlipSelection) { IsEnabled = Ctx.SelectedAny },
            new MenuActionItem("Shuffle Selection", Phosphor.Bold.ShuffleAngular, Ctx.ShuffleSelection) { IsEnabled = Ctx.SelectedAny },
            new MenuActionItem("Apply Group to Selection", Phosphor.Bold.ShuffleAngular, Ctx.ApplyGroupToSelection) { IsEnabled = Ctx.SelectedAny },
            new MenuActionItem("Re-snap all notes", Phosphor.Bold.ArrowsClockwise, Ctx.ReSnapAll),
            new MenuSpacerItem(),
            new MenuActionItem("Select all", Phosphor.Bold.SelectionAll, Ctx.SelectAll),
            new MenuActionItem("Delete", Phosphor.Bold.Trash, Ctx.DeleteSelected),
            new MenuSpacerItem(),
            new MenuActionItem("Editor Keymap...", Phosphor.Bold.Keyboard, Ctx.ShowKeymap)
        })
    ];
}
