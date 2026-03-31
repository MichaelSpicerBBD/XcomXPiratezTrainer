using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class PossibleMission
{
    [YamlMember(Alias = "region")]   public string Region { get; set; } = string.Empty;
    [YamlMember(Alias = "missions")] public Dictionary<string, int>? Missions { get; set; }
}
