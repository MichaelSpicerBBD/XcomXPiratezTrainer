using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class SaveHeader
{
    [YamlMember(Alias = "name")]    public string Name { get; set; } = string.Empty;
    [YamlMember(Alias = "version")] public string Version { get; set; } = string.Empty;
    [YamlMember(Alias = "engine")]  public string Engine { get; set; } = string.Empty;
    [YamlMember(Alias = "build")]   public string Build { get; set; } = string.Empty;
    [YamlMember(Alias = "time")]    public GameTime Time { get; set; } = new();
    [YamlMember(Alias = "mods")]    public List<string> Mods { get; set; } = [];
}
