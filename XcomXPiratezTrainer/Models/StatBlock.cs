using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class StatBlock
{
    [YamlMember(Alias = "tu")]          public int Tu { get; set; }
    [YamlMember(Alias = "stamina")]     public int Stamina { get; set; }
    [YamlMember(Alias = "health")]      public int Health { get; set; }
    [YamlMember(Alias = "bravery")]     public int Bravery { get; set; }
    [YamlMember(Alias = "reactions")]   public int Reactions { get; set; }
    [YamlMember(Alias = "firing")]      public int Firing { get; set; }
    [YamlMember(Alias = "throwing")]    public int Throwing { get; set; }
    [YamlMember(Alias = "strength")]    public int Strength { get; set; }
    [YamlMember(Alias = "psiStrength")] public int PsiStrength { get; set; }
    [YamlMember(Alias = "psiSkill")]    public int PsiSkill { get; set; }
    [YamlMember(Alias = "melee")]       public int Melee { get; set; }
    [YamlMember(Alias = "mana")]        public int Mana { get; set; }
}
