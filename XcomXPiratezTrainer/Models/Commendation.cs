using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Commendation
{
    [YamlMember(Alias = "commendationName")] public string CommendationName { get; set; } = string.Empty;
    [YamlMember(Alias = "noun")]             public string Noun { get; set; } = string.Empty;
    [YamlMember(Alias = "decorationLevel")]  public int DecorationLevel { get; set; }
}
