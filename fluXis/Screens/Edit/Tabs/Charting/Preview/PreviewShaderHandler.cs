using System;
using System.Collections.Generic;
using System.Linq;
using fluXis.Graphics.Shaders;
using fluXis.Map.Structures.Events.Shaders;
using osu.Framework.Allocation;
using osu.Framework.Graphics.Containers;
using osu.Framework.Utils;

namespace fluXis.Screens.Edit.Tabs.Charting.Preview;

public partial class PreviewShaderHandler : CompositeComponent
{
    [Resolved]
    private EditorClock clock { get; set; }

    public ShaderStackContainer ShaderStack { get; set; }

    public IEnumerable<ShaderEvent> ShaderEvents { get; set; } = [];

    protected override void Update()
    {
        base.Update();

        if (ShaderStack is null)
            return;

        var groups = ShaderEvents.GroupBy(x => x.Type);

        foreach (var group in groups)
            handleGroup(group.Key, group);
    }

    private void handleGroup(ShaderType type, IEnumerable<ShaderEvent> events)
    {
        var container = ShaderStack.GetShader(type);
        if (container == null) return;

        var list = container.Strengths;
        var current = events.LastOrDefault(e => e.Time <= clock.CurrentTime);

        if (current == null)
        {
            for (int i = 0; i < list.Count; i++) list[i] = 0;
            return;
        }

        int count = Math.Max(list.Count, current.EndParameters.Count);
        while (list.Count < count) list.Add(0);

        static float get(List<float> l, int i) => i < l.Count ? l[i] : 0;

        bool finished = current.Duration <= 0 || clock.CurrentTime >= current.Time + current.Duration;
        var previous = finished ? null : events.LastOrDefault(e => e.Time < current.Time);

        for (int i = 0; i < count; i++)
        {
            float end = get(current.EndParameters, i);

            if (finished)
            {
                list[i] = end;
                continue;
            }

            float start = current.UseStartValue
                ? get(current.StartParameters, i)
                : previous is null ? 0 : get(previous.EndParameters, i);

            list[i] = clock.CurrentTime < current.Time
                ? start
                : Interpolation.ValueAt(clock.CurrentTime, start, end, current.Time, current.Time + current.Duration, current.Easing);
        }
    }
}
