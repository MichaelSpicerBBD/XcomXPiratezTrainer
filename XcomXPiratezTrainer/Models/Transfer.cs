using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Transfer
{
    [YamlMember(Alias = "hours")]      public int Hours { get; set; }
    [YamlMember(Alias = "engineers")]  public int Engineers { get; set; }
    [YamlMember(Alias = "scientists")] public int Scientists { get; set; }
}
