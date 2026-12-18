using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.UserInterface.Menus;
using fluXis.Graphics.UserInterface.Menus.Items;
using fluXis.Screens.Edit.Menus.Contexts;
using osu.Framework.Allocation;

namespace fluXis.Screens.Edit.Menus.Verify;

public partial class VerifyTabMenuGroup(IReadOnlyDependencyContainer dependencies, EditorMenuContext ctx)
    : FluXisMenuGroup<EditorMenuContext>(dependencies, ctx)
{
    protected override FluXisMenuItem[] CreateItems() =>
    [
        new MenuExpandItem("Edit", Phosphor.Bold.PencilSimple,
        [
            new MenuActionItem("Apply Offset...", Phosphor.Bold.Clock, Ctx.Edit.ApplyOffset),
            new MenuSpacerItem(),
            new MenuActionItem("Editor Keymap...", Phosphor.Bold.Keyboard, Ctx.Edit.ShowKeymap)
        ])
    ];
}
