using Darp.Luau;
using fluXis.Scripting.Attributes;
using fluXis.Storyboards;

namespace fluXis.Scripting.Models.Storyboarding.Elements;

[LuauUserdata("StoryboardOutlineBox")]
[LuaDefinition("storyboard")]
public partial class LuaStoryboardOutlineBox : LuaStoryboardElement
{
    protected override StoryboardElementType Type => StoryboardElementType.OutlineBox;

    [LuauMember("border")]
    public float Border { get; set; }

    public override StoryboardElement Build()
    {
        var el = base.Build();
        el.Parameters["border"] = Border;
        return el;
    }
}
