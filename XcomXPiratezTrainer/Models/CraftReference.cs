using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class CraftReference
{
    [YamlMember(Alias = "lon")]  public double Lon { get; set; }
    [YamlMember(Alias = "lat")]  public double Lat { get; set; }
    [YamlMember(Alias = "type")] public string Type { get; set; } = string.Empty;
    [YamlMember(Alias = "id")]   public int Id { get; set; }
}
