using System.Runtime.InteropServices;
using fluXis.Map.Structures.Events.Shaders;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Shaders.Types;
using osuTK;

namespace fluXis.Graphics.Shaders.Steps;

public class SplitScreenShaderStep : ShaderStep<SplitScreenShaderStep.SplitScreenParameters>
{
    protected override string FragmentShader => "SplitScreen";
    public override ShaderType Type => ShaderType.SplitScreen;

    public override bool ShouldRender => Strengths[0] > 0;

    public override void UpdateParameters(IFrameBuffer current) => ParameterBuffer.Data = ParameterBuffer.Data with
    {
        TexSize = current.Size,
        SplitsInv = new Vector2(1.0f / Strengths[1], 1.0f / Strengths[2]),
        Strength = Strengths[0],
        SplitsX = (int)Strengths[1],
        SplitsY = (int)Strengths[2]
    };

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public record struct SplitScreenParameters
    {
        public UniformVector2 TexSize;
        public UniformVector2 SplitsInv;
        public UniformFloat Strength;
        public UniformInt SplitsX;
        public UniformInt SplitsY;
        private readonly UniformPadding4 pad1;
    }
}
