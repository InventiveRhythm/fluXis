using System;
using System.Collections.Generic;
using System.Linq;
using Darp.Luau;
using fluXis.Scripting.Attributes;
using fluXis.Storyboards;
using Newtonsoft.Json.Linq;
using osu.Framework.Graphics;

namespace fluXis.Scripting.Models.Storyboarding;

[LuauUserdata("StoryboardElement")]
[LuaDefinition("storyboard")]
public partial class LuaStoryboardElement : ILuaModel
{
    protected virtual StoryboardElementType Type => StoryboardElementType.Script;

    [LuauMember("layer")]
    public StoryboardLayer Layer { get; set; }

    [LuauMember("time")]
    public float StartTime { get; set; }

    [LuauMember("endtime")]
    public float EndTime { get; set; }

    [LuauMember("anchor")]
    public Anchor Anchor { get; set; } = Anchor.TopLeft;

    [LuauMember("origin")]
    public Anchor Origin { get; set; } = Anchor.TopLeft;

    [LuauMember("x")]
    public float StartX { get; set; }

    [LuauMember("y")]
    public float StartY { get; set; }

    [LuauMember("z")]
    public int ZIndex { get; set; }

    [LuauMember("blend")]
    public bool Blending { get; set; }

    [LuauMember("blendMode")]
    public DefaultBlendingParameters BlendingMode { get; set; } = DefaultBlendingParameters.Add;

    [LuauMember("width")]
    public float Width { get; set; }

    [LuauMember("height")]
    public float Height { get; set; }

    [LuauMember("color")]
    public uint Color { get; set; } = 0xffffffff;

    public List<LuaStoryboardAnimation> Animations { get; set; } = new();
    public Dictionary<string, JToken> ExtraParameters { get; set; } = new();

#nullable enable
    /// <summary>
    /// applies a new animation to this element
    /// </summary>
    /// <param name="type">the type of animation</param>
    /// <param name="time">when this animation starts in ms (absolute from map start)</param>
    /// <param name="len">the total length of this animation in ms</param>
    /// <param name="startVal">the value this animation starts with (input based on type). leave nil or empty to not use startVal</param>
    /// <param name="endVal">the value this animation ends with (input based on type)</param>
    /// <param name="ease">the easing function used for this animation</param>
    [LuauMember("animate")]
    public void AddAnimation([LuaCustomType(typeof(StoryboardAnimationType))] string type, float time, float len, [LuaCanBeNull] string? startVal, string endVal,
                             [LuaCustomType(typeof(Easing))] string ease) =>
        Animations.Add(new LuaStoryboardAnimation(this)
        {
            StartTime = time,
            Duration = len,
            Easing = Enum.TryParse<Easing>(ease, out var easing) ? easing : Easing.None,
            Type = Enum.Parse<StoryboardAnimationType>(type),
            UseStartValue = !string.IsNullOrEmpty(startVal),
            Start = startVal ?? "",
            End = endVal,
        });
#nullable restore

    // [LuauMember("param")]
    public object GetParameter(string key, object fallback)
    {
        if (!ExtraParameters.TryGetValue(key, out var value))
            return fallback;

        return value.ToObject<object>();
    }

    public virtual StoryboardElement Build() => new()
    {
        Type = Type,
        ZIndex = ZIndex,
        Layer = Layer,
        StartTime = StartTime,
        EndTime = EndTime,
        Anchor = Anchor,
        Origin = Origin,
        StartX = StartX,
        StartY = StartY,
        Blending = Blending,
        BlendingMode = BlendingMode,
        Width = Width,
        Height = Height,
        Color = Color,
        Animations = Animations.Select(a => a.Build()).ToList()
    };

    public static LuaStoryboardElement FromElement(StoryboardElement element) => new()
    {
        ZIndex = element.ZIndex,
        Layer = element.Layer,
        StartTime = (float)element.StartTime,
        EndTime = (float)element.EndTime,
        Anchor = element.Anchor,
        Origin = element.Origin,
        StartX = element.StartX,
        StartY = element.StartY,
        Blending = element.Blending,
        BlendingMode = element.BlendingMode,
        Width = element.Width,
        Height = element.Height,
        Color = element.Color,
        ExtraParameters = element.Parameters
    };
}
