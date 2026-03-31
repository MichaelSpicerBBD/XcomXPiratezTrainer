using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class AlienMission
{
    [YamlMember(Alias = "type")]            public string Type { get; set; } = string.Empty;
    [YamlMember(Alias = "region")]          public string Region { get; set; } = string.Empty;
    [YamlMember(Alias = "race")]            public string Race { get; set; } = string.Empty;
    [YamlMember(Alias = "nextWave")]        public int NextWave { get; set; }
    [YamlMember(Alias = "nextUfoCounter")]  public int NextUfoCounter { get; set; }
    [YamlMember(Alias = "spawnCountdown")]  public int SpawnCountdown { get; set; }
    [YamlMember(Alias = "liveUfos")]        public int LiveUfos { get; set; }
    [YamlMember(Alias = "uniqueID")]        public int UniqueID { get; set; }
    [YamlMember(Alias = "missionSiteZone")] public int MissionSiteZone { get; set; }
}
