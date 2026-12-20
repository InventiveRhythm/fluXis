using System;
using System.Collections.Frozen;
using System.Linq;
using System.Reflection;
using fluXis.Utils.Attributes;

namespace fluXis.Map.Structures.Events.Shaders;

public static class ShaderTypeExtensions
{
    private static readonly FrozenDictionary<ShaderType, int> min_params =
        Enum.GetValues<ShaderType>().ToFrozenDictionary(
            t => t,
            t =>
            {
                var member = typeof(ShaderType).GetField(t.ToString())!;
                var attrs = member.GetCustomAttributes<ShaderStrengthAttribute>();

                int max = attrs.Select(a => a.Index).Prepend(0).Max();

                return max + 1;
            });

    public static int GetMinParams(this ShaderType type) => min_params[type];
}
