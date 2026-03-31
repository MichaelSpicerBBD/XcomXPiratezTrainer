using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class SoldierDiary
{
    [YamlMember(Alias = "commendations")] public List<Commendation> Commendations { get; set; } = [];
}
