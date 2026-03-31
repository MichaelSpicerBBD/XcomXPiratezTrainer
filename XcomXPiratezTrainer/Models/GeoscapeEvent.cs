using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class GeoscapeEvent
{
    [YamlMember(Alias = "name")]           public string Name { get; set; } = string.Empty;
    [YamlMember(Alias = "spawnCountdown")] public int SpawnCountdown { get; set; }
}
