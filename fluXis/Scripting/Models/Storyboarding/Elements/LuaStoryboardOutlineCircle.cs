using Darp.Luau;
using fluXis.Scripting.Attributes;
using fluXis.Storyboards;

namespace fluXis.Scripting.Models.Storyboarding.Elements;

[LuauUserdata("StoryboardOutlineCircle")]
[LuaDefinition("storyboard")]
public partial class LuaStoryboardOutlineCircle : LuaStoryboardElement
{
    protected override StoryboardElementType Type => StoryboardElementType.OutlineCircle;

    [LuauMember("border")]
    public float Border { get; set; }

    public override StoryboardElement Build()
    {
        var el = base.Build();
        el.Parameters["border"] = Border;
        return el;
    }
}
