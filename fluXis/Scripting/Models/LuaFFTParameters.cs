using Darp.Luau;
using fluXis.Audio.FFT.Structures.Processor;

namespace fluXis.Scripting.Models;

/// <summary>
/// Wrapper class for FFTParameters' presets. The actual definitions are in <see cref="FFTParameters"/>
/// </summary>
public class LuaFFTParameters : ILuaModel
{
    [LuauMember("Default")]
    public FFTParameters Default => FFTParameters.Default;

    [LuauMember("Reactive")]
    public FFTParameters Reactive => FFTParameters.Reactive;

    [LuauMember("Smooth")]
    public FFTParameters Smooth => FFTParameters.Smooth;
}
