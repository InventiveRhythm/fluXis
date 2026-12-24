using Darp.Luau;
using fluXis.Scripting.Attributes;
using fluXis.Storyboards;

namespace fluXis.Scripting.Models.Storyboarding.Elements;

[LuauUserdata("StoryboardSprite")]
[LuaDefinition("storyboard")]
public partial class LuaStoryboardSprite : LuaStoryboardElement
{
    protected override StoryboardElementType Type => StoryboardElementType.Sprite;

    [LuauMember("texture")]
    public string TexturePath { get; set; } = string.Empty;

    public override StoryboardElement Build()
    {
        var el = base.Build();
        el.Parameters["file"] = TexturePath;
        return el;
    }
}
