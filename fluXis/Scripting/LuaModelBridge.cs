using System.Linq;
using System.Reflection;
using Darp.Luau;
using fluXis.Utils.Extensions;

namespace fluXis.Scripting;

public class LuaModelBridge(LuauState state, ILuaModel model, int version) : ILuauUserdata<LuaModelBridge>
{
    private readonly LuauState state = state;
    private readonly ILuaModel model = model;
    private readonly int version = version;

    public static void Register(LuauUserdataRegistry<LuaModelBridge> registry)
    {
        registry.TypeName = "ModelBridge";
        registry.AddMetamethod(LuauMetamethod.Index, args =>
        {
            var bridge = args[1].Get<LuaModelBridge>();
            var model = bridge.model;
            var name = args[2].Get<string>();

            var props = model.GetType()
                             .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                             .Select<PropertyInfo, (string name, PropertyInfo prop)>(x => (x.GetCustomAttribute<LuauMemberAttribute>()?.Name, x))
                             .Where(x => x.prop != null)
                             .ToArray();

            var match = props.FirstOrDefault(x => x.name == name);
            if (match.prop is not null)
                return LuauReturn.Ok(LuaExtensions.ConvertToLua(match.prop.GetValue(model), bridge.state, bridge.version));

            var methods = model.GetType()
                               .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                               .Select<MethodInfo, (string name, MethodInfo info)>(x => (x.GetCustomAttribute<LuauMemberAttribute>()?.Name, x))
                               .Where(x => x.info != null)
                               .ToArray();

            var methodMatch = methods.FirstOrDefault(x => x.name == name);
            if (methodMatch.info is not null)
                return LuauReturn.Ok(methodMatch.info.CreateLuaFunction(model, bridge.state, bridge.version));

            return LuauReturn.Ok(new IntoLuau());
        });
    }
}
