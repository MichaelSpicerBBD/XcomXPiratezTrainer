using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class CraftWeaponSlot
{
    [YamlMember(Alias = "type")] public int Type { get; set; }
}
