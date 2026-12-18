using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.Sprites.Text;
using fluXis.Graphics.UserInterface.Buttons;
using fluXis.Graphics.UserInterface.Color;
using fluXis.Graphics.UserInterface.Text;
using fluXis.Map.Structures.Bases;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Platform;
using osuTK;

namespace fluXis.Screens.Edit.UI.Variable;

public partial class EditorVariableScrollGroups : Container
{
    [Resolved]
    private Editor editor { get; set; }

    [Resolved]
    private Clipboard clipboard { get; set; }

    private EditorMap map { get; }
    private IHasGroups groups { get; }

    private FillFlowContainer<ScrollGroupTag> scrollGroupTagContainer;
    private FluXisTextBox newGroupTextBox;
    private FluXisSpriteText noGroupsText;

    public EditorVariableScrollGroups(EditorMap map, IHasGroups groups)
    {
        this.map = map;
        this.groups = groups;
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        RelativeSizeAxes = Axes.X;
        AutoSizeAxes = Axes.Y;
        CornerRadius = 8;
        Masking = true;

        Children = new Drawable[]
        {
            new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = Theme.Background3,
            },
            new GridContainer
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                ColumnDimensions = new[]
                {
                    new Dimension(GridSizeMode.Distributed),
                },
                RowDimensions = new[]
                {
                    new Dimension(GridSizeMode.Absolute, 32f),
                    new Dimension(GridSizeMode.Absolute, 2f), // spacing
                    new Dimension(GridSizeMode.AutoSize),
                    new Dimension(GridSizeMode.Absolute, 2f), // spacing
                    new Dimension(GridSizeMode.Absolute, 32f)
                },
                Content = new[]
                {
                    new Drawable[]
                    {
                        new Container
                        {
                            RelativeSizeAxes = Axes.Both,
                            Children = new Drawable[]
                            {
                                new FluXisSpriteText
                                {
                                    X = 12,
                                    Anchor = Anchor.CentreLeft,
                                    Origin = Anchor.CentreLeft,
                                    Text = "Target Groups"
                                },
                                new FillFlowContainer
                                {
                                    Direction = FillDirection.Horizontal,
                                    Anchor = Anchor.CentreRight,
                                    Origin = Anchor.CentreRight,
                                    AutoSizeAxes = Axes.Both,
                                    Children = new Drawable[]
                                    {
                                        new IconButton
                                        {
                                            Icon = Phosphor.Bold.Selection,
                                            ButtonSize = 32,
                                            IconSize = 14,
                                            CornerRadius = 0,
                                            TooltipText = "Add groups from selected objects.",
                                            Action = addGroupsFromSelection
                                        },
                                        new IconButton
                                        {
                                            Icon = Phosphor.Bold.Copy,
                                            ButtonSize = 32,
                                            IconSize = 14,
                                            CornerRadius = 0,
                                            TooltipText = "Copy groups from this event.",
                                            Action = copy
                                        },
                                        new IconButton
                                        {
                                            Icon = Phosphor.Bold.Clipboard,
                                            ButtonSize = 32,
                                            IconSize = 14,
                                            CornerRadius = 0,
                                            TooltipText = "Paste groups.",
                                            Action = paste
                                        }
                                    }
                                }
                            }
                        }
                    },
                    new Drawable[] { new Box { RelativeSizeAxes = Axes.Both, Colour = Theme.Background4 } },
                    new Drawable[]
                    {
                        new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            AutoSizeAxes = Axes.Y,
                            Children = new Drawable[]
                            {
                                scrollGroupTagContainer = new FillFlowContainer<ScrollGroupTag>
                                {
                                    Margin = new MarginPadding(8),
                                    Spacing = new Vector2(8, 8),
                                    RelativeSizeAxes = Axes.X,
                                    AutoSizeAxes = Axes.Y,
                                    Direction = FillDirection.Full,
                                },
                                noGroupsText = new FluXisSpriteText
                                {
                                    Margin = new MarginPadding(8),
                                    Colour = Theme.Text2,
                                    WebFontSize = 12,
                                    Text = "No groups."
                                }
                            }
                        }
                    },
                    new Drawable[] { new Box { RelativeSizeAxes = Axes.Both, Colour = Theme.Background4 } },
                    new Drawable[]
                    {
                        new Container
                        {
                            RelativeSizeAxes = Axes.Both,
                            Children = new Drawable[]
                            {
                                newGroupTextBox = new FluXisTextBox
                                {
                                    BackgroundInactive = Theme.Background3,
                                    BackgroundActive = Theme.Background3,
                                    PlaceholderText = "Add new group...",
                                    RelativeSizeAxes = Axes.Both,
                                    FontSize = 14,
                                    ReleaseFocusOnCommit = false, // feels a lot better this way imo
                                    OnCommitAction = () =>
                                    {
                                        addGroup(newGroupTextBox.Text);
                                        newGroupTextBox.Text = "";
                                    }
                                },
                                new IconButton
                                {
                                    Icon = Phosphor.Bold.Plus,
                                    Anchor = Anchor.TopRight,
                                    Origin = Anchor.TopRight,
                                    ButtonSize = 32,
                                    IconSize = 14,
                                    CornerRadius = 0,
                                    Action = () =>
                                    {
                                        addGroup(newGroupTextBox.Text);
                                        newGroupTextBox.Text = "";
                                    }
                                }
                            }
                        }
                    },
                }
            }
        };

        updateTags();
    }

    private void updateTags()
    {
        scrollGroupTagContainer.Clear();

        foreach (var group in groups.Groups)
        {
            if (group.StartsWith('$')) continue; // hide lane groups

            scrollGroupTagContainer.Add(new ScrollGroupTag(this, group));
        }

        noGroupsText.Alpha = scrollGroupTagContainer.Count == 0 ? 1f : 0f;
    }

    private void addGroup(string groupName)
    {
        if (groups.Groups.Contains(groupName) || string.IsNullOrWhiteSpace(groupName) || groupName.StartsWith('$') || groupName.Contains(','))
            return;

        scrollGroupTagContainer.Add(new ScrollGroupTag(this, groupName));
        groups.Groups.Add(groupName);
        map.Update(groups);
        noGroupsText.Alpha = 0f;
    }

    private void addGroupsFromSelection()
    {
        if (editor.ChartingContainer != null)
        {
            foreach (var obj in editor.ChartingContainer.BlueprintContainer.SelectionHandler.SelectedObjects)
            {
                if (string.IsNullOrEmpty(obj.Group))
                    continue;

                addGroup(obj.Group);
            }
        }
    }

    private void removeTag(ScrollGroupTag tag)
    {
        groups.Groups.Remove(tag.Group);
        map.Update(groups);
        scrollGroupTagContainer.Remove(tag, true);
        noGroupsText.Alpha = scrollGroupTagContainer.Count == 0 ? 1f : 0f;
    }

    private void copy()
    {
        var gr = groups.Groups.FindAll(g => !string.IsNullOrEmpty(g) && !g.StartsWith('$') && !g.Contains(','));

        // maybe serializing to json would be better?
        string groupString = string.Join(",", gr);
        clipboard.SetText($"Groups[{groupString}]");
    }

    private void paste()
    {
        var clipboardText = clipboard.GetText();
        if (string.IsNullOrEmpty(clipboardText))
            return;

        if (!clipboardText.StartsWith("Groups[") || !clipboardText.EndsWith("]")) // this is to prevent ppl from pasting absolutely any kind of text as scroll groups
            return; // send notification instead of silently stopping there?

        var groupString = clipboardText.Substring(7, clipboardText.Length - 8);

        foreach (var g in groupString.Split(","))
        {
            addGroup(g);
        }
    }

    internal partial class ScrollGroupTag : Container
    {
        private readonly EditorVariableScrollGroups editorScrollGroups;
        public readonly string Group;

        public ScrollGroupTag(EditorVariableScrollGroups editorScrollGroups, string group)
        {
            this.editorScrollGroups = editorScrollGroups;
            Group = group;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            AutoSizeAxes = Axes.X;
            Height = 20;
            CornerRadius = 4;
            Masking = true;

            Children = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = Theme.Background5,
                },
                new FillFlowContainer
                {
                    Margin = new MarginPadding { Left = 6, Right = 6, Top = 4, Bottom = 4 },
                    Spacing = new Vector2(4, 0),
                    Direction = FillDirection.Horizontal,
                    AutoSizeAxes = Axes.Both,
                    Anchor = Anchor.CentreLeft,
                    Origin = Anchor.CentreLeft,
                    Children = new Drawable[]
                    {
                        new FluXisSpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            WebFontSize = 10,
                            Text = Group
                        },
                        new IconButton
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Icon = Phosphor.Bold.X,
                            ButtonSize = 14,
                            IconSize = 8,
                            Action = () =>
                            {
                                editorScrollGroups.removeTag(this);
                            }
                        }
                    }
                }
            };
        }
    }
}
