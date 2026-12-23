using System;
using System.Collections.Generic;
using osu.Framework.Graphics.Transforms;
using osu.Framework.Utils;

namespace fluXis.Utils.Transforms;

public class ListItemTransform<TElement, T> : Transform<TElement, T>
    where T : class, ITransformable
{
    private readonly int index;
    private readonly Func<T, IList<TElement>> getList;

    public override string TargetMember { get; }

    public ListItemTransform(string listName, int index, Func<T, IList<TElement>> getList)
    {
        this.index = index;
        this.getList = getList;
        TargetMember = $"{listName}[{index}]";
    }

    private IList<TElement> resolve(T d)
    {
        var list = getList(d);
        while (list.Count <= index) list.Add(default);
        return list;
    }

    protected override void Apply(T d, double time) => resolve(d)[index] = valueAt(time);

    protected override void ReadIntoStartValue(T d) => StartValue = resolve(d)[index];

    private TElement valueAt(double time)
    {
        if (time < StartTime) return StartValue;

        return time >= EndTime ? EndValue : Interpolation.ValueAt(time, StartValue, EndValue, StartTime, EndTime, Easing);
    }
}
