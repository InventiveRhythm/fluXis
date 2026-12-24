using Darp.Luau;
using fluXis.Configuration;
using fluXis.Scripting.Attributes;

namespace fluXis.Scripting.Models;

// in storyboard for now, until effect scripting gets worked on more
[LuauUserdata("Settings")]
[LuaDefinition("storyboard", Name = "settings", Public = true)]
public partial class LuaSettings : ILuaModel
{
    [LuauMember("scrollspeed")]
    public float ScrollSpeed { get; }

    [LuauMember("upscroll")]
    public bool UpScroll { get; }

    public LuaSettings(FluXisConfig config)
    {
        ScrollSpeed = config.Get<float>(FluXisSetting.ScrollSpeed);
        UpScroll = config.Get<ScrollDirection>(FluXisSetting.ScrollDirection) == ScrollDirection.Up;
    }
}
