using System;
using System.Collections.Generic;
using System.Linq;
using fluXis.Graphics.Sprites.Text;
using fluXis.Graphics.UserInterface.Color;
using fluXis.Map.Structures.Bases;
using fluXis.Map.Structures.Events.Shaders;
using fluXis.Screens.Edit.Tabs.Shared.Points.List;
using fluXis.Screens.Edit.UI.Variable;
using fluXis.Screens.Edit.UI.Variable.Preset;
using fluXis.Utils.Attributes;
using JetBrains.Annotations;
using Midori.Utils;
using osu.Framework.Bindables;
using osu.Framework.Graphics;

namespace fluXis.Screens.Edit.Tabs.Charting.Points.Entries.Event;

public partial class ShaderEntry : PointListEntry
{
    protected override string Text => "Shader";
    protected override Colour4 Color => Theme.Shader;

    private ShaderEvent shader => Object as ShaderEvent;

    public ShaderEntry(ShaderEvent obj)
        : base(obj)
    {
    }

    public override ITimedObject CreateClone() => shader.JsonCopy();

    protected override Drawable[] CreateValueContent()
    {
        var text = $"{shader.ShaderName} {(int)shader.Duration}ms (";

        if (shader.UseStartValue)
            text += $"{shader.StartParameters.First()} > ";

        text += $"{shader.EndParameters.First()})";

        return new Drawable[]
        {
            new FluXisSpriteText
            {
                Text = text,
                Colour = Color
            }
        };
    }

    protected override IEnumerable<Drawable> CreateSettings()
    {
        var startValToggle = new EditorVariableToggle
        {
            Text = "Use Start Value",
            TooltipText = "Enables whether start values should be used.",
            Bindable = new Bindable<bool>(shader.UseStartValue),
            OnValueChanged = enabled =>
            {
                shader.UseStartValue = enabled;
                Map.Update(shader);
            }
        };

        var settings = new List<Drawable>
        {
            new EditorVariableLength<ShaderEvent>(Map, shader, BeatLength),
            new EditorVariableDropdown<ShaderType>
            {
                Text = "Shader",
                TooltipText = "The shader to apply to the playfield.",
                CurrentValue = shader.Type,
                Items = Enum.GetValues<ShaderType>(),
                OnValueChanged = value =>
                {
                    RequestClose?.Invoke(); // until there is a way to refresh
                    shader.Type = value;

                    var max = getMax(value);

                    for (int i = 0; i < shader.StartParameters.Count; i++)
                        shader.StartParameters[i] = Math.Clamp(shader.StartParameters[i], 0, max[i]);

                    for (int i = 0; i < shader.EndParameters.Count; i++)
                        shader.EndParameters[i] = Math.Clamp(shader.EndParameters[i], 0, max[i]);

                    Map.Update(shader);
                    OpenSettings();
                }
            },
            startValToggle
        };

        var attrs = shader.Type.TryGetAllAttributes<ShaderType, ShaderStrengthAttribute>(out var a) ? a : new ShaderStrengthAttribute[] { new() };

        foreach (var attribute in attrs)
        {
            if (attribute.Single)
            {
                settings.Add(new EditorVariableSlider<float>
                {
                    Text = attribute.ParamName ?? "Strength",
                    TooltipText = attribute.Tooltip ?? string.Empty,
                    CurrentValue = shader.StartParameters[attribute.Index],
                    Min = attribute.Min,
                    Max = attribute.Max,
                    Step = attribute.Step,
                    OnValueChanged = value =>
                    {
                        shader.StartParameters[attribute.Index] = value;
                        shader.EndParameters[attribute.Index] = value;
                        Map.Update(shader);
                    }
                });
            }
            else
            {
                settings.AddRange(new Drawable[]
                {
                    new EditorVariableSlider<float>
                    {
                        Enabled = startValToggle.Bindable,
                        Text = "Start " + (attribute.ParamName ?? "Strength"),
                        TooltipText = attribute.Tooltip ?? string.Empty,
                        CurrentValue = shader.StartParameters[attribute.Index],
                        Min = attribute.Min,
                        Max = attribute.Max,
                        Step = attribute.Step,
                        OnValueChanged = value =>
                        {
                            shader.StartParameters[attribute.Index] = value;
                            Map.Update(shader);
                        }
                    },
                    new EditorVariableSlider<float>
                    {
                        Text = "End " + (attribute.ParamName ?? "Strength"),
                        TooltipText = attribute.Tooltip ?? string.Empty,
                        CurrentValue = shader.EndParameters[attribute.Index],
                        Min = attribute.Min,
                        Max = attribute.Max,
                        Step = attribute.Step,
                        OnValueChanged = value =>
                        {
                            shader.EndParameters[attribute.Index] = value;
                            Map.Update(shader);
                        }
                    }
                });
            }
        }

        settings.Add(new EditorVariableEasing<ShaderEvent>(Map, shader));
        return base.CreateSettings().Concat(settings);
    }

    [CanBeNull]
    private List<float> getMax(ShaderType type)
    {
        if (!type.TryGetAllAttributes<ShaderType, ShaderStrengthAttribute>(out var attrs))
            return null;

        int count = attrs.Select(x => x.Index).DefaultIfEmpty(1).Max();

        return
        [
            .. Enumerable.Range(1, count)
                         .Select(i => attrs.FirstOrDefault(x => x.Index == i)?.Max ?? 1f)
        ];
    }
}
