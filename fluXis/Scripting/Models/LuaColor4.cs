using Darp.Luau;
using fluXis.Scripting.Attributes;
using osuTK.Graphics;

namespace fluXis.Scripting.Models;

[LuauUserdata("Color4")]
[LuaDefinition("struct")]
public partial class LuaColor4 : ILuaModel
{
    public Color4 TKColor4 => new(R, G, B, A);

    [LuauMember("r")]
    public float R { get; set; }

    [LuauMember("g")]
    public float G { get; set; }

    [LuauMember("b")]
    public float B { get; set; }

    [LuauMember("a")]
    public float A { get; set; }

    public LuaColor4(Color4 col)
        : this(col.R, col.G, col.B, col.A)
    {
    }

    /// <summary>
    /// Create a new Color4 from RGBA ranging from 0-1
    /// </summary>
    [LuaConstructor]
    public LuaColor4(float r, float g, float b, float a)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }
}
