using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Facility
{
    [YamlMember(Alias = "type")] public string Type { get; set; } = string.Empty;
    [YamlMember(Alias = "x")]    public int X { get; set; }
    [YamlMember(Alias = "y")]    public int Y { get; set; }
}
