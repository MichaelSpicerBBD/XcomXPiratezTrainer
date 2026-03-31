using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class Craft
{
    [YamlMember(Alias = "lon")]          public double Lon { get; set; }
    [YamlMember(Alias = "lat")]          public double Lat { get; set; }
    [YamlMember(Alias = "id")]           public int Id { get; set; }
    [YamlMember(Alias = "speedLon")]     public double SpeedLon { get; set; }
    [YamlMember(Alias = "speedLat")]     public double SpeedLat { get; set; }
    [YamlMember(Alias = "speedRadian")]  public double SpeedRadian { get; set; }
    [YamlMember(Alias = "speed")]        public int Speed { get; set; }
    [YamlMember(Alias = "type")]         public string Type { get; set; } = string.Empty;
    [YamlMember(Alias = "fuel")]         public int Fuel { get; set; }
    [YamlMember(Alias = "damage")]       public int Damage { get; set; }
    [YamlMember(Alias = "shield")]       public int Shield { get; set; }
    [YamlMember(Alias = "weapons")]      public List<CraftWeaponSlot> Weapons { get; set; } = [];
    [YamlMember(Alias = "items")]        public Dictionary<string, int> Items { get; set; } = [];
    [YamlMember(Alias = "status")]       public string Status { get; set; } = string.Empty;
    [YamlMember(Alias = "lonAuto")]      public double LonAuto { get; set; }
    [YamlMember(Alias = "latAuto")]      public double LatAuto { get; set; }
}
