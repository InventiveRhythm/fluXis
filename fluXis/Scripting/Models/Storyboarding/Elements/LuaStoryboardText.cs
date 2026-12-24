using Darp.Luau;
using fluXis.Scripting.Attributes;
using fluXis.Storyboards;

namespace fluXis.Scripting.Models.Storyboarding.Elements;

[LuauUserdata("StoryboardText")]
[LuaDefinition("storyboard")]
public partial class LuaStoryboardText : LuaStoryboardElement
{
    protected override StoryboardElementType Type => StoryboardElementType.Text;

    [LuauMember("size")]
    public float FontSize { get; set; } = 20;

    [LuauMember("text")]
    public string Text { get; set; } = "text";

    [LuauMember("renderBoundsOnly")]
    public bool RenderBoundsOnly { get; set; }

    public override StoryboardElement Build()
    {
        var el = base.Build();
        el.Parameters["size"] = FontSize;
        el.Parameters["text"] = Text;
        el.Parameters["renderBoundsOnly"] = RenderBoundsOnly;
        return el;
    }
}
