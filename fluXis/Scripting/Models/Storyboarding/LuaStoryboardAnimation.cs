using fluXis.Storyboards;
using osu.Framework.Graphics;

namespace fluXis.Scripting.Models.Storyboarding;

public partial class LuaStoryboardAnimation(LuaStoryboardElement parent) : ILuaModel
{
    public double StartTime { get; set; }
    public double Duration { get; set; }
    public Easing Easing { get; set; }
    public StoryboardAnimationType Type { get; set; }
    public bool UseStartValue { get; set; } = true;
    public string Start { get; set; }
    public string End { get; set; }

    public LuaStoryboardElement ParentElement = parent;

    // TODO:
    // this is probably a bad idea for the future but also I don't think that building parent element for every animation is the right approach
    // It will be kept as null for now since we don't access lua animations' parent elements
    public StoryboardAnimation Build() => new(null)
    {
        StartTime = StartTime,
        Duration = Duration,
        Easing = Easing,
        Type = Type,
        UseStartValue = UseStartValue,
        StartValue = Start,
        ValueEnd = End
    };
}
