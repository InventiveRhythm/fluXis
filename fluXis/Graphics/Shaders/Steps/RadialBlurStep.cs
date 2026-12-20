using System.Runtime.InteropServices;
using fluXis.Map.Structures.Events.Shaders;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Shaders.Types;
using osu.Framework.Utils;
using osuTK;

namespace fluXis.Graphics.Shaders.Steps;

public class RadialBlurStep : ShaderStep<RadialBlurStep.BlurParameters>
{
    protected override string FragmentShader => "RadialBlur";
    public override ShaderType Type => ShaderType.RadialBlur;

    public override bool ShouldRender => !Precision.AlmostEquals(Strengths[0], 0);

    public override void UpdateParameters(IFrameBuffer current)
    {
        float sigma = (Strengths[0] / 4f) + 0.5f;

        ParameterBuffer.Data = ParameterBuffer.Data with
        {
            TexSize = current.Size,
            Position = new Vector2((Strengths[1] + 1f) / 2f, (-Strengths[2] + 1f) / 2f),
            Sigma = sigma,
        };
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public record struct BlurParameters
    {
        public UniformVector2 TexSize;
        public UniformVector2 Position;
        public UniformFloat Sigma;
        public UniformPadding12 pad1;
    }
}
