using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Soldier
{
    [YamlMember(Alias = "type")]               public string Type { get; set; } = string.Empty;
    [YamlMember(Alias = "id")]                 public int Id { get; set; }
    [YamlMember(Alias = "name")]               public string Name { get; set; } = string.Empty;
    [YamlMember(Alias = "nationality")]        public int Nationality { get; set; }
    [YamlMember(Alias = "initialStats")]       public StatBlock InitialStats { get; set; } = new();
    [YamlMember(Alias = "currentStats")]       public StatBlock CurrentStats { get; set; } = new();
    [YamlMember(Alias = "rank")]               public int Rank { get; set; }
    [YamlMember(Alias = "craft")]              public CraftReference? Craft { get; set; }
    [YamlMember(Alias = "gender")]             public int Gender { get; set; }
    [YamlMember(Alias = "look")]               public int Look { get; set; }
    [YamlMember(Alias = "lookVariant")]        public int LookVariant { get; set; }
    [YamlMember(Alias = "missions")]           public int Missions { get; set; }
    [YamlMember(Alias = "kills")]              public int Kills { get; set; }
    [YamlMember(Alias = "stuns")]              public int Stuns { get; set; }
    [YamlMember(Alias = "armor")]              public string Armor { get; set; } = string.Empty;
    [YamlMember(Alias = "improvement")]        public int Improvement { get; set; }
    [YamlMember(Alias = "psiStrImprovement")]  public int PsiStrImprovement { get; set; }
    [YamlMember(Alias = "diary")]              public SoldierDiary Diary { get; set; } = new();
}
