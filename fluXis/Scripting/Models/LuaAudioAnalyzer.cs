using fluXis.Audio.FFT;
using fluXis.Audio.FFT.Structures.Processor;
using fluXis.Scripting.Attributes;
using fluXis.Utils.Extensions;
using JetBrains.Annotations;
using NLua;

namespace fluXis.Scripting.Models;

[LuaDefinition("audio", Name = "AudioAnalyzer", Public = true)]
public class LuaAudioAnalyzer : ILuaModel
{
    [CanBeNull]
    private AudioAnalyzer analyzer { get; }

    private Lua lua { get; }

    public LuaAudioAnalyzer([CanBeNull] AudioAnalyzer analyzer, Lua lua = null)
    {
        this.analyzer = analyzer;
        this.lua = lua;
    }

    [LuaMember(Name = "AmplitudesInRange")]
    public LuaTable GetAmplitudesInRange(
        double startTime,
        double endTime,
        double interval,
        [LuaCanBeNull] int? amplitudeCount = AudioAnalyzer.FFT_BINS,
        FFTParameters? parameters = null
    )
        => analyzer?.GetAmplitudes(
            (int)startTime,
            (int)endTime,
            (int)interval,
            amplitudeCount ?? AudioAnalyzer.FFT_BINS,
            (parameters is null) ? null : new FFTProcessor(parameters)
        ).ToLuaTable(lua);
}
