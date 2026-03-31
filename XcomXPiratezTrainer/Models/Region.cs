using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Region
{
    [YamlMember(Alias = "type")]          public string Type { get; set; } = string.Empty;
    [YamlMember(Alias = "activityXcom")]  public List<int> ActivityXcom { get; set; } = [];
    [YamlMember(Alias = "activityAlien")] public List<int> ActivityAlien { get; set; } = [];
}
