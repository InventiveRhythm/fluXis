using System.Linq;
using fluXis.Configuration.Experiments;
using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.UserInterface.Menus;
using fluXis.Graphics.UserInterface.Menus.Items;
using fluXis.Graphics.UserInterface.Panel;
using fluXis.Graphics.UserInterface.Panel.Presets;
using fluXis.Map;
using fluXis.Online.Fluxel;
using fluXis.Screens.Edit.Menus.Contexts;
using fluXis.Screens.Edit.UI;
using osu.Framework.Allocation;

namespace fluXis.Screens.Edit.Menus;

public partial class EditorFileMenuGroup(IReadOnlyDependencyContainer dependencies, EditorLoader loader, FileMenuContext ctx)
    : FluXisMenuGroup<FileMenuContext>(dependencies, ctx)
{
    [Resolved]
    private ExperimentConfigManager experiments { get; set; }

    [Resolved]
    private MapStore mapStore { get; set; }

    [Resolved]
    private PanelContainer panels { get; set; }

    [Resolved]
    private IAPIClient api { get; set; }

    [Resolved]
    private Editor editor { get; set; }

    [Resolved]
    private EditorMap editorMap { get; set; }

    protected override FluXisMenuItem[] CreateItems() =>
    [
        new MenuExpandItem("File", Phosphor.Bold.File, new FluXisMenuItem[]
        {
            new MenuActionItem("Save", Phosphor.Bold.FloppyDisk, Ctx.SaveAct) { IsEnabled = () => editor.HasUnsavedChanges },
            new MenuToggleItem("Auto Save", Phosphor.Bold.FloppyDisk, Ctx.AutoSave),
            new MenuSpacerItem(),
            new MenuActionItem("Create new difficulty...", Phosphor.Bold.Plus, () => panels.Content = new EditorDifficultyCreationPanel
            {
                OnCreate = Ctx.CreateNewDiffAct
            }) { IsEnabled = Ctx.CanSave },
            new MenuActionItem("Switch to difficulty", Phosphor.Bold.ArrowsLeftRight, () => { })
            {
                IsEnabled = () => editorMap.MapSet.Maps.Count > 1,
                Items = editorMap.MapSet.Maps.Where(x => x.ID != editorMap.RealmMap.ID)
                                 .Select(x => new MenuActionItem(x.Difficulty, Phosphor.Bold.Circle, () => loader.SwitchTo(x))).ToList()
            },
            new MenuActionItem("Delete difficulty...", Phosphor.Bold.Trash, () =>
            {
                panels.Content = new ConfirmDeletionPanel(() =>
                {
                    mapStore.DeleteDifficulty(editorMap.MapSet, editorMap.RealmMap);

                    var set = mapStore.GetFromGuid(editorMap.MapSet.ID);
                    var other = set.Maps.FirstOrDefault(x => x.ID != editorMap.RealmMap.ID);
                    loader.SwitchTo(other);
                }, itemName: "difficulty");
            })
            {
                IsEnabled = () => editorMap.MapSet.Maps.Count > 1 && Ctx.CanSave()
            },
            new MenuSpacerItem(),
            new MenuActionItem("Export", Phosphor.Bold.Package, Ctx.ExportAct),
            new MenuActionItem("Upload...", Phosphor.Bold.Upload, Ctx.StartUploadAct) { IsEnabled = () => Ctx.CanSave() && api.IsLoggedIn },
            new MenuActionItem("Submit to Queue...", Phosphor.Bold.Upload, Ctx.SubmitToQueueAct) { IsEnabled = () => editorMap.MapSet.OnlineID > 0 && api.IsLoggedIn },
            new MenuSpacerItem(),
            new MenuActionItem("Open Song Folder", Phosphor.Bold.FolderOpen, Ctx.OpenFolderAct),
            experiments.Get<bool>(ExperimentConfig.LrcFeatures) ? new MenuActionItem("Export notes as .lrc", Phosphor.Bold.List, Ctx.ExportNotesAct) : null,
            experiments.Get<bool>(ExperimentConfig.LrcFeatures) ? new MenuActionItem("Import .lrc as notes", Phosphor.Bold.List, Ctx.ImportNotesAct) : null,
            new MenuSpacerItem(),
            new MenuActionItem("Exit", Phosphor.Bold.DoorOpen, MenuItemType.Dangerous, Ctx.TryExitAct)
        }.Where(x => x != null)),
    ];
}
