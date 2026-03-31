using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class AlienStrategy
{
    [YamlMember(Alias = "regions")]          public Dictionary<string, int> Regions { get; set; } = [];
    [YamlMember(Alias = "possibleMissions")] public List<PossibleMission> PossibleMissions { get; set; } = [];
}
