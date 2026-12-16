using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using fluXis.Audio;
using fluXis.Graphics.Containers;
using fluXis.Graphics.Sprites.Icons;
using fluXis.Graphics.Sprites.Text;
using fluXis.Graphics.UserInterface;
using fluXis.Graphics.UserInterface.Buttons;
using fluXis.Graphics.UserInterface.Buttons.Presets;
using fluXis.Graphics.UserInterface.Color;
using fluXis.Graphics.UserInterface.Files;
using fluXis.Graphics.UserInterface.Form;
using fluXis.Graphics.UserInterface.Panel;
using fluXis.Graphics.UserInterface.Panel.Presets;
using fluXis.Localization;
using fluXis.Online;
using fluXis.Online.API.Models.Users;
using fluXis.Online.API.Payloads;
using fluXis.Online.API.Payloads.Users;
using fluXis.Online.API.Requests;
using fluXis.Online.API.Requests.Upload;
using fluXis.Online.API.Requests.Users;
using fluXis.Online.Drawables.Images;
using fluXis.Online.Fluxel;
using fluXis.Overlay.Network.Tabs.Account;
using fluXis.Overlay.Notifications;
using fluXis.Overlay.Notifications.Tasks;
using fluXis.Screens.Edit.Tabs.Setup.Entries;
using fluXis.Utils;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Framework.Logging;
using osuTK;

namespace fluXis.Overlay.Network.Tabs;

#nullable enable

public partial class DashboardAccountTab : DashboardTab
{
    public override LocalisableString Title => LocalizationStrings.Dashboard.Account;
    public override IconUsage Icon => Phosphor.Bold.GearSix;
    public override DashboardTabType Type => DashboardTabType.Account;

    [Resolved]
    private IAPIClient api { get; set; } = null!;

    [Resolved]
    private UserCache users { get; set; } = null!;

    [Resolved]
    private NotificationManager notifications { get; set; } = null!;

    [Resolved]
    private PanelContainer panels { get; set; } = null!;

    [Resolved]
    private UISamples samples { get; set; } = null!;

    private APIUser user = null!;
    private FluXisScrollContainer editContent = null!;
    private Container unsavedContent = null!;

    private FormInput displayNameEntry = null!;
    private FormInput aboutmeEntry = null!;
    private FormInput pronounsEntry = null!;

    private bool hasUnsavedChanges;
    private bool saving;

    private readonly Dictionary<string, string> uploadCache = [];

    [BackgroundDependencyLoader]
    private void load()
    {
        Header.Child = new DashboardAccountLogoutButton();
        Content.Children = new Drawable[]
        {
            editContent = new FluXisScrollContainer
            {
                RelativeSizeAxes = Axes.Both
            },
            unsavedContent = new CircularContainer
            {
                Width = 644,
                AutoSizeAxes = Axes.Y,
                Anchor = Anchor.BottomCentre,
                Origin = Anchor.BottomCentre,
                Margin = new MarginPadding(12),
                Masking = true,
                Alpha = 0,
                Y = 40,
                Children = new Drawable[]
                {
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = Theme.Background3
                    },
                    new FluXisSpriteText
                    {
                        Text = "There are unsaved changes.",
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        WebFontSize = 14,
                        X = 16
                    },
                    new FillFlowContainer
                    {
                        AutoSizeAxes = Axes.Both,
                        Direction = FillDirection.Horizontal,
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                        Spacing = new Vector2(8),
                        Padding = new MarginPadding(8),
                        Children = new Drawable[]
                        {
                            new FluXisButton
                            {
                                Size = new Vector2(128, 32),
                                FontSize = FluXisSpriteText.GetWebFontSize(14),
                                Data = new CancelButtonData("Reset", reset)
                            },
                            new FluXisButton
                            {
                                Size = new Vector2(128, 32),
                                FontSize = FluXisSpriteText.GetWebFontSize(14),
                                Data = new ButtonData
                                {
                                    Text = "Save",
                                    Action = save,
                                    Color = Theme.Highlight,
                                    TextColor = Theme.Background2
                                }
                            }
                        }
                    }
                }
            }
        };
    }

    private FillFlowContainer createContent()
    {
        return new FillFlowContainer
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            Direction = FillDirection.Vertical,
            Padding = new MarginPadding { Top = 12 },
            Spacing = new Vector2(16),
            Children = new Drawable[]
            {
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    Height = 250,
                    Children = new Drawable[]
                    {
                        new ClickableContainer
                        {
                            Size = new Vector2(250),
                            CornerRadius = 30,
                            Masking = true,
                            Children = new Drawable[]
                            {
                                new LoadWrapper<DrawableAvatar>
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    LoadContent = () => new DrawableAvatar(user)
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Anchor = Anchor.Centre,
                                        Origin = Anchor.Centre
                                    }
                                },
                                new ImageSelector.ImageEditHover()
                            },
                            Action = () =>
                            {
                                samples.Click();
                                panels.Content = new FileSelect
                                {
                                    OnFileSelected = file => _ = uploadImage(file, false),
                                    AllowedExtensions = user.IsSupporter ? FluXisGame.SUPPORTER_PROFILE_ASSET_EXTENSIONS : FluXisGame.PROFILE_ASSET_EXTENSIONS
                                };
                            }
                        },
                        new ClickableContainer
                        {
                            Size = new Vector2(750, 250),
                            CornerRadius = 30,
                            Masking = true,
                            Anchor = Anchor.TopRight,
                            Origin = Anchor.TopRight,
                            Children = new Drawable[]
                            {
                                new LoadWrapper<DrawableBanner>
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    LoadContent = () => new DrawableBanner(user)
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Anchor = Anchor.Centre,
                                        Origin = Anchor.Centre
                                    }
                                },
                                new ImageSelector.ImageEditHover()
                            },
                            Action = () =>
                            {
                                samples.Click();
                                panels.Content = new FileSelect
                                {
                                    OnFileSelected = file => _ = uploadImage(file, true),
                                    AllowedExtensions = user.IsSupporter ? FluXisGame.SUPPORTER_PROFILE_ASSET_EXTENSIONS : FluXisGame.PROFILE_ASSET_EXTENSIONS
                                };
                            }
                        }
                    }
                },
                new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Direction = FillDirection.Full,
                    Anchor = Anchor.TopCentre,
                    Origin = Anchor.TopCentre,
                    Padding = new MarginPadding { Vertical = 20 },
                    Spacing = new Vector2(32),
                    Children = new Drawable[]
                    {
                        new DashboardAccountCategory("Account")
                        {
                            Children = new Drawable[]
                            {
                                new FormInput("Username", user.Username) { ReadOnly = true }
                            }
                        },
                        new DashboardAccountCategory("Auth")
                        {
                            Children = new Drawable[]
                            {
                                new DashboardAccountButton
                                {
                                    LabelText = "Setup 2FA",
                                    ButtonText = "Setup",
                                    Alpha = .5f
                                }
                            }
                        },
                        new DashboardAccountCategory("Vanity")
                        {
                            Children = new Drawable[]
                            {
                                displayNameEntry = new FormInput("Display Name", user.DisplayName)
                                {
                                    Placeholder = "...",
                                    OnValueChanged = updateUnsavedStatus
                                },
                                aboutmeEntry = new FormInput("About Me", user.AboutMe)
                                {
                                    Placeholder = "Tell the world about yourself...",
                                    OnValueChanged = updateUnsavedStatus
                                },
                                pronounsEntry = new FormInput("Pronouns", user.Pronouns)
                                {
                                    Placeholder = "../..",
                                    OnValueChanged = updateUnsavedStatus
                                }
                            }
                        },
                        new DashboardAccountCategory("Misc")
                        {
                            Children = [new SetupButton("Code Redemption", "Click to redeem code.", redeemCode)]
                        }
                    }
                }
            }
        };
    }

    private void updateUnsavedStatus(object? _ = null, object? __ = null)
    {
        hasUnsavedChanges = false;

        hasUnsavedChanges |= displayNameEntry.Value != user.DisplayName;
        hasUnsavedChanges |= aboutmeEntry.Value != user.AboutMe;
        hasUnsavedChanges |= pronounsEntry.Value != user.Pronouns;

        if (hasUnsavedChanges)
            unsavedContent.FadeIn(400).MoveToY(0, 600, Easing.OutQuint);
        else
            unsavedContent.FadeOut(400).MoveToY(40, 600, Easing.OutQuint);
    }

    private void save()
    {
        if (saving || !hasUnsavedChanges)
            return;

        saving = true;

        var req = new UserProfileUpdateRequest(user.ID, new UserProfileUpdatePayload
        {
            DisplayName = getValue(user.DisplayName, displayNameEntry.Value),
            AboutMe = getValue(user.AboutMe, aboutmeEntry.Value),
            Pronouns = getValue(user.Pronouns, pronounsEntry.Value)
        });

        req.Success += res =>
        {
            user = res.Data;
            saving = false;
            updateUnsavedStatus();
        };

        req.Failure += ex =>
        {
            updateUnsavedStatus();
            saving = false;
            notifications.SendError("Failed to save changes!", ex.Message);
        };

        api.PerformRequestAsync(req);

        string? getValue(string? original, string? val) => val == original ? null : val;
    }

    private async Task uploadImage(FileInfo file, bool banner)
    {
        var notification = new TaskNotificationData
        {
            Text = $"{(banner ? "Banner" : "Avatar")} Update",
            TextWorking = "Uploading..."
        };

        Schedule(() => notifications.AddTask(notification));
        var bytes = await File.ReadAllBytesAsync(file.FullName);
        var hash = MapUtils.GetHash(bytes);

        if (!uploadCache.TryGetValue(hash, out var key))
        {
            var aur = new AssetUploadRequest("profile", bytes);
            aur.Progress += progress;
            await api.PerformRequestAsync(aur);

            if (!aur.IsSuccessful)
            {
                fail(aur.FailReason);
                return;
            }

            key = aur.Response.Data;
            uploadCache[hash] = key;
        }

        var parameters = new UserProfileUpdatePayload();
        if (banner) parameters.Banner = key;
        else parameters.Avatar = key;

        var req = new UserProfileUpdateRequest(user.ID, parameters);
        req.Progress += progress;
        await api.PerformRequestAsync(req);

        if (!req.IsSuccessful)
        {
            fail(req.FailReason);
            return;
        }

        uploadCache.Remove(hash);

        Schedule(() =>
        {
            if (banner) users.TriggerBannerUpdate(user.ID, req.Response.Data.BannerHash);
            else users.TriggerAvatarUpdate(user.ID, req.Response.Data.AvatarHash);
        });

        void progress(long cur, long max) => Schedule(() =>
        {
            var prog = cur / (float)max;
            notification.Progress = prog;
            notification.State = prog >= 1 ? LoadingState.UnknownProgress : LoadingState.Working;
        });

        void fail(Exception? ex) => Schedule(() =>
        {
            notification.TextFailed = ex?.Message ?? "something happened. we don't know.";
            notification.State = LoadingState.Failed;
        });
    }

    private void reset()
    {
        displayNameEntry.Value = user.DisplayName;
        aboutmeEntry.Value = user.AboutMe;
        pronounsEntry.Value = user.Pronouns;

        updateUnsavedStatus();
    }

    private void redeemCode()
    {
        panels.Add(new FormPanel<CodeRedeemPayload>(Phosphor.Bold.Ticket, "Redeem Code", new CodeRedeemPayload(), (form, payload) =>
        {
            form.StartLoading();

            var req = new CodeRedeemRequest(payload);
            req.Success += _ => Schedule(() =>
            {
                form.StopLoading();
                form.Close();
            });
            req.Failure += ex => Schedule(() =>
            {
                form.StopLoading(false);
                notifications.SendError("Failed to redeem code!", ex.Message);
            });

            api.PerformRequestAsync(req);

            return false;
        }, "Redeem"));
    }

    public override void Enter()
    {
        base.Enter();

        editContent.Clear();

        if (api.User.Value is null)
            return;

        StartLoading();

        var req = new UserRequest(api.User.Value.ID);
        req.Success += res =>
        {
            StopLoading();
            user = res.Data;
            editContent.Child = createContent();
        };
        req.Failure += ex =>
        {
            StopLoading();
            Logger.Error(ex, "Failed to get user!");
            notifications.SendError("Failed to get self!", ex.Message);
        };

        api.PerformRequestAsync(req);
    }
}
