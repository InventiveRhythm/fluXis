using System;
using osu.Framework.Bindables;

namespace fluXis.Screens.Edit.Menus.Contexts;

public record FileMenuContext(
    Action<Map.CreateNewMapParameters> CreateNewDiffAct,
    Action SaveAct,
    Action ExportAct,
    Action StartUploadAct,
    Action SubmitToQueueAct,
    Action OpenFolderAct,
    Action TryExitAct,
    Action ExportNotesAct,
    Action ImportNotesAct,
    Func<bool> CanSave,
    Bindable<bool> AutoSave
);
