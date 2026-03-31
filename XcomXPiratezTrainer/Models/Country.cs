using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Country
{
    [YamlMember(Alias = "type")]          public string Type { get; set; } = string.Empty;
    [YamlMember(Alias = "funding")]       public List<int> Funding { get; set; } = [];
    [YamlMember(Alias = "activityXcom")]  public List<int> ActivityXcom { get; set; } = [];
    [YamlMember(Alias = "activityAlien")] public List<int> ActivityAlien { get; set; } = [];
}
