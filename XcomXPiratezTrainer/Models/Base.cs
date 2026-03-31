using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Base
{
    [YamlMember(Alias = "lon")]        public double Lon { get; set; }
    [YamlMember(Alias = "lat")]        public double Lat { get; set; }
    [YamlMember(Alias = "name")]       public string Name { get; set; } = string.Empty;
    [YamlMember(Alias = "facilities")] public List<Facility> Facilities { get; set; } = [];
    [YamlMember(Alias = "soldiers")]   public List<Soldier> Soldiers { get; set; } = [];
    [YamlMember(Alias = "crafts")]     public List<Craft> Crafts { get; set; } = [];
    [YamlMember(Alias = "items")]      public Dictionary<string, int> Items { get; set; } = [];
    [YamlMember(Alias = "transfers")]  public List<Transfer>? Transfers { get; set; }
    [YamlMember(Alias = "scientists")] public int Scientists { get; set; }
    [YamlMember(Alias = "engineers")]  public int Engineers { get; set; }
}
