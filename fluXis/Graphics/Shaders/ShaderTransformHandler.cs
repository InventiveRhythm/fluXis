using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;

namespace fluXis.Graphics.Shaders;

public partial class ShaderTransformHandler : CompositeComponent, IHasStrengths
{
    public override bool RemoveCompletedTransforms => false;

    private IHasStrengths shader { get; }

    public List<float> Strengths => shader.Strengths;

    public ShaderTransformHandler(IHasStrengths shader)
    {
        this.shader = shader;
        Name = (shader as ShaderStep)?.Type.ToString() ?? "";
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        RelativeSizeAxes = Axes.Both;
    }
}
