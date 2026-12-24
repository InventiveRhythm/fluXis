using Darp.Luau;
using fluXis.Scripting.Attributes;
using fluXis.Storyboards;

namespace fluXis.Scripting.Models.Storyboarding.Elements;

[LuauUserdata("StoryboardSkinSprite")]
[LuaDefinition("storyboard")]
public partial class LuaStoryboardSkinSprite : LuaStoryboardElement
{
    protected override StoryboardElementType Type => StoryboardElementType.SkinSprite;

    [LuauMember("sprite")]
    public SkinSprite Sprite { get; set; }

    [LuauMember("lane")]
    public int Lane { get; set; }

    [LuauMember("keycount")]
    public int Keycount { get; set; }

    public LuaStoryboardSkinSprite(SkinSprite spr)
    {
        Sprite = spr;
    }

    public override StoryboardElement Build()
    {
        var el = base.Build();
        el.Parameters["sprite"] = (int)Sprite;
        el.Parameters["lane"] = Lane;
        el.Parameters["keycount"] = Keycount;
        return el;
    }
}
