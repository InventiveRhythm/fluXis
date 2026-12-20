using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using fluXis.Graphics.Shaders;
using fluXis.Graphics.Sprites.Icons;
using fluXis.Map.Structures.Bases;
using fluXis.Screens.Edit.Tabs.Charting.Playfield;
using fluXis.Utils.Attributes;
using fluXis.Utils.Extensions;
using Newtonsoft.Json;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Logging;
using rhym;
using YamlDotNet.Serialization;

namespace fluXis.Map.Structures.Events.Shaders;

[Description("Applies shader effects to the entire screen.")]
[Icon(FluXisIconType.Shader)]
[ResourceLocation("flux:events/shader")]
public partial class ShaderEvent : IMapEvent, IHasDuration, IHasEasing, IHasStartValue<List<float>>
{
    [JsonProperty("time")]
    public double Time { get; set; }

    [JsonProperty("lane")]
    public int Lane { get; set; }

    [JsonProperty("group", DefaultValueHandling = DefaultValueHandling.Ignore)]
    public string Group { get; set; }

    [Hidden]
    [JsonProperty("shader"), YamlIgnore]
    public string ShaderName
    {
        get => Type.ToString();
        set
        {
            if (Enum.TryParse<ShaderType>(value, out var type))
                Type = type;
            else
                Logger.Log($"Failed to parse {value} as {nameof(ShaderType)}!", LoggingTarget.Runtime, LogLevel.Error);
        }
    }

    [JsonIgnore]
    public ShaderType Type { get; set; } = ShaderType.Bloom;

    [JsonProperty("duration")]
    public double Duration { get; set; }

    [JsonProperty("ease")]
    public Easing Easing { get; set; }

    [JsonProperty("use-start")]
    public bool UseStartValue { get; set; }

    [JsonProperty("start-params")]
    [JsonConverter(typeof(ShaderParamsConverter))]
    public List<float> StartParameters { get; set; } = new();

    [Hidden]
    [JsonIgnore, YamlIgnore]
    public List<float> StartValue
    {
        get => StartParameters;
        set => StartParameters = value;
    }

    [JsonProperty("end-params")]
    [JsonConverter(typeof(ShaderParamsConverter))]
    public List<float> EndParameters { get; set; } = new();

    [JsonProperty("params"), YamlIgnore]
    [JsonConverter(typeof(ShaderParamsConverter))]
    [Obsolete($"Use {nameof(EndParameters)} instead.")]
    public List<float> Parameters { set => EndParameters = value; }

    public void Apply(ShaderTransformHandler shader)
    {
        int n = Math.Max(Type.GetMinParams(), Math.Max(StartParameters.Count, EndParameters.Count));

        using (shader.BeginAbsoluteSequence(Time))
        {
            for (int i = 0; i < n; i++)
            {
                if (UseStartValue)
                    shader.StrengthTo(i, i < StartParameters.Count ? StartParameters[i] : 0);

                shader.StrengthTo(i, i < EndParameters.Count ? EndParameters[i] : 0, Math.Max(Duration, 0), Easing);
            }
        }
    }

    public IEnumerable<Drawable> CreateObjectOverlay(EditorDrawableObject obj)
    {
        var flow = (FillFlowContainer)ITimedObject.CreateDefaultOverlay(obj).First();
        flow.Add(ITimedObject.CreateSmallText(obj, () => ShaderName));
        flow.Add(ITimedObject.CreateSmallText(obj, () =>
        {
            var sh = "";
            if (UseStartValue) sh += $"{StartParameters.First()} > ";
            sh += $"{EndParameters.First()}";
            return sh;
        }));
        yield return flow;
    }
}
