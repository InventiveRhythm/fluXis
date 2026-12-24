using System;
using Darp.Luau;
using fluXis.Scripting.Attributes;
using fluXis.Skinning;
using fluXis.Storyboards;

namespace fluXis.Scripting.Models.Skinning;

[LuauUserdata("Skin")]
[LuaDefinition("skin", Name = "skin", Public = true)]
public partial class LuaSkin : ILuaModel
{
    private ISkin skin { get; }

    public LuaSkin(ISkin skin)
    {
        this.skin = skin;
    }

    /// <summary>
    /// gets the aspect ratio of a skin sprite. returns 1 if not available
    /// </summary>
    [LuauMember("sprratio")]
    public float GetSpriteRatio([LuaCustomType(typeof(SkinSprite))] string str)
        => skin.GetSpriteAspectRatio(Enum.TryParse<SkinSprite>(str, out var s) ? s : SkinSprite.HitObject) ?? 1;

    [LuauMember("colwidth")]
    public int GetColumnWidth(int mode)
    {
        try
        {
            return skin.SkinJson.GetKeymode(mode).ColumnWidth;
        }
        catch
        {
            return 0;
        }
    }

    [LuauMember("hitpos")]
    public int GetHitPosition(int mode)
    {
        try
        {
            return skin.SkinJson.GetKeymode(mode).HitPosition;
        }
        catch
        {
            return 0;
        }
    }

    [LuauMember("recoffset")]
    public int GetReceptorOffset(int mode)
    {
        try
        {
            return skin.SkinJson.GetKeymode(mode).ReceptorOffset;
        }
        catch
        {
            return 0;
        }
    }

    [LuauMember("recfirst")]
    public bool GetReceptorsFirst(int mode)
    {
        try
        {
            return skin.SkinJson.GetKeymode(mode).ReceptorsFirst;
        }
        catch
        {
            return false;
        }
    }
}
