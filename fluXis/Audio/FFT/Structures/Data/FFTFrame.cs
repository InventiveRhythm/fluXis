using System.Linq;
using Darp.Luau;

namespace fluXis.Audio.FFT.Structures.Data;

public readonly struct FFTFrame
{
    [LuauMember("amplitudes")]
    public float[] Amplitudes { get; }

    [LuauMember("bands")]
    public FFTBands Bands { get; }

    public FFTFrame(float[] amplitudes, FFTBands bands)
    {
        Amplitudes = amplitudes;
        Bands = bands;
    }

    [LuauMember("IsSilent")]
    public bool IsSilent(double threshold = 0.03)
        => Amplitudes.Length == 0 || Amplitudes.Max() < threshold;

    [LuauMember("DetectBeat")]
    public bool DetectBeat(double threshold = 0.7)
        => Amplitudes.Length > 0 && Amplitudes.Max() > threshold;

    [LuauMember("GetPeakAmplitude")]
    public double GetPeakAmplitude()
        => Amplitudes.Length > 0 ? Amplitudes.Max() : 0;

    [LuauMember("GetAverageAmplitude")]
    public double GetAverageAmplitude()
        => Amplitudes.Length > 0 ? Amplitudes.Average() : 0;

    [LuauMember("GetPeakFrequencyBin")]
    public int GetPeakFrequencyBin()
    {
        if (Amplitudes.Length == 0) return -1;

        var max = Amplitudes.Max();
        return System.Array.IndexOf(Amplitudes, max);
    }
}
