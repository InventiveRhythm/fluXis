using Darp.Luau;
using fluXis.Audio.FFT;
using fluXis.Audio.FFT.Structures.Processor;
using fluXis.Scripting.Attributes;
using fluXis.Utils.Extensions;
using JetBrains.Annotations;

namespace fluXis.Scripting.Models;

// [LuauUserdata("AudioAnalyzer")]
[LuaDefinition("audio", Name = "AudioAnalyzer", Public = true)]
public partial class LuaAudioAnalyzer : ILuaModel
{
    [CanBeNull]
    private AudioAnalyzer analyzer { get; }

    private LuauState lua { get; }

    public LuaAudioAnalyzer([CanBeNull] AudioAnalyzer analyzer, LuauState lua = null)
    {
        this.analyzer = analyzer;
        this.lua = lua;
    }

    [LuauMember("AmplitudesInRange")]
    public LuauTable GetAmplitudesInRange(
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
        ).ToLuaTable(lua) ?? lua.CreateTable();
}
