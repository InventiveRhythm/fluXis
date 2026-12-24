using Darp.Luau;
using fluXis.Map;
using fluXis.Scripting.Attributes;

namespace fluXis.Scripting.Models.Storyboarding;

[LuauUserdata("Metadata")]
[LuaDefinition("storyboard", Name = "metadata", Public = true)]
public partial class LuaMetadata : ILuaModel
{
    /// <summary>
    /// the non-romanized title of the current map
    /// </summary>
    [LuauMember("title")]
    public string Title { get; }

    /// <summary>
    /// the non-romanized artist of the current map
    /// </summary>
    [LuauMember("artist")]
    public string Artist { get; }

    [LuauMember("mapper")]
    public string Mapper { get; }

    /// <summary>
    /// difficulty name of the current map
    /// </summary>
    [LuauMember("difficulty")]
    public string Difficulty { get; }

    /// <summary>
    /// relative path to the background image
    /// </summary>
    [LuauMember("background")]
    public string Background { get; }

    /// <summary>
    /// relative path to the cover image
    /// </summary>
    [LuauMember("cover")]
    public string Cover { get; }

    public LuaMetadata(PlayableMap map)
    {
        Title = map.Title;
        Artist = map.Artist;
        Mapper = map.Creator;
        Difficulty = map.Difficulty;
        Background = map.BackgroundFile;
        Cover = map.CoverFile;
    }
}
