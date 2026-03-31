using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class GameTime
{
    [YamlMember(Alias = "second")]  public int Second { get; set; }
    [YamlMember(Alias = "minute")]  public int Minute { get; set; }
    [YamlMember(Alias = "hour")]    public int Hour { get; set; }
    [YamlMember(Alias = "weekday")] public int Weekday { get; set; }
    [YamlMember(Alias = "day")]     public int Day { get; set; }
    [YamlMember(Alias = "month")]   public int Month { get; set; }
    [YamlMember(Alias = "year")]    public int Year { get; set; }
}
