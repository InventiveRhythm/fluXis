using Darp.Luau;

namespace fluXis.Audio.FFT.Structures.Data;

public readonly struct FFTBands
{
    [LuauMember("low")]
    public float Low { get; }

    [LuauMember("mid")]
    public float Mid { get; }

    [LuauMember("high")]
    public float High { get; }

    [LuauMember("total")]
    public float Total { get; }

    public FFTBands(float low, float mid, float high, float total)
    {
        Low = low;
        Mid = mid;
        High = high;
        Total = total;
    }

    [LuauMember("GetDominantBand")]
    public FFTBandType GetDominantBand()
    {
        if (Low >= Mid && Low >= High)
            return FFTBandType.Low;
        if (Mid >= Low && Mid >= High)
            return FFTBandType.Mid;

        return FFTBandType.High;
    }
}
