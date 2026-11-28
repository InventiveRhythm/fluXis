using System;

namespace fluXis.Scripting.Attributes;

/// <summary>
/// We cannot get the [CanBeNull] jetbrains attribute and checking nullability for primitive types sucks.
/// </summary>
[AttributeUsage(AttributeTargets.All)]
public class LuaCanBeNull : Attribute;
