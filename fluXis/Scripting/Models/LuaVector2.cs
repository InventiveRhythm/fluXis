using Darp.Luau;
using fluXis.Scripting.Attributes;
using osuTK;

namespace fluXis.Scripting.Models;

[LuauUserdata(nameof(Vector2))]
[LuaDefinition("struct")]
public sealed partial class LuaVector2 : ILuaModel
{
    public Vector2 TKVector => new(X, Y);

    [LuauMember("x")]
    public float X { get; set; }

    [LuauMember("y")]
    public float Y { get; set; }

    public LuaVector2(Vector2 vec)
        : this(vec.X, vec.Y)
    {
    }

    [LuaConstructor]
    public LuaVector2(float x, float y)
    {
        X = x;
        Y = y;
    }
}
