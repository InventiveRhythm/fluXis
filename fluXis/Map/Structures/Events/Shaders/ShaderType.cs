using fluXis.Utils.Attributes;

namespace fluXis.Map.Structures.Events.Shaders;

public enum ShaderType
{
    Bloom,
    Greyscale,
    Invert,

    [ShaderStrength(0, Max = 20f, Step = 1f)]
    Chromatic,
    Mosaic,
    Noise,
    Vignette,
    Retro,
    HueShift,

    [ShaderStrength(0, ParamName = "X Strength", Tooltip = "The strength of the glitch effect on the x-axis.")]
    [ShaderStrength(1, ParamName = "Y Strength", Tooltip = "The strength of the glitch effect on the y-axis.")]
    [ShaderStrength(2, ParamName = "Block Size", Tooltip = "The size of the glitch blocks.")]
    Glitch,

    [ShaderStrength(0)]
    [ShaderStrength(1, Max = 16f, Step = 1f, ParamName = "Splits X", Tooltip = "Amount of splits on X axis.", Single = true)]
    [ShaderStrength(2, Max = 16f, Step = 1f, ParamName = "Splits Y", Tooltip = "Amount of splits on Y axis.", Single = true)]
    SplitScreen,

    [ShaderStrength(0, Min = -1f)]
    FishEye,

    [ShaderStrength(0)]
    [ShaderStrength(1, ParamName = "Scale", Tooltip = "Scale factor of each consecutive reflection.")]
    Reflections,

    [ShaderStrength(ParamName = "Amount")]
    [ShaderStrength(1, ParamName = "Speed")]
    Glitch2,

    GaussianBlur,

    [ShaderStrength(0, Min = -1f)]
    [ShaderStrength(1, Min = -1f, ParamName = "CenterX", Tooltip = "Horizontal center of the blur.")]
    [ShaderStrength(2, Min = -1f, ParamName = "CenterY", Tooltip = "Vertical center of the blur.")]
    RadialBlur,

    [ShaderStrength(0, Min = -1f)]
    [ShaderStrength(1, Min = -1f, ParamName = "CenterX", Tooltip = "Horizontal center of the blur.")]
    [ShaderStrength(2, Min = -1f, ParamName = "CenterY", Tooltip = "Vertical center of the blur.")]
    ZoomBlur,

    [ShaderStrength(0)]
    [ShaderStrength(1, Min = -180f, Max = 180f, Step = 1f, ParamName = "Angle", Tooltip = "The direction of the motion blur in degrees.")]
    MotionBlur
}
