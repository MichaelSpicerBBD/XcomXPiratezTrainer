using YamlDotNet.Serialization;

namespace XcomXPiratezTrainer.Models;

public class SaveData
{
    [YamlMember(Alias = "difficulty")]                  public int Difficulty { get; set; }
    [YamlMember(Alias = "end")]                         public int End { get; set; }
    [YamlMember(Alias = "monthsPassed")]                public int MonthsPassed { get; set; }
    [YamlMember(Alias = "daysPassed")]                  public int DaysPassed { get; set; }
    [YamlMember(Alias = "vehiclesLost")]                public int VehiclesLost { get; set; }
    [YamlMember(Alias = "graphRegionToggles")]          public string GraphRegionToggles { get; set; } = string.Empty;
    [YamlMember(Alias = "graphCountryToggles")]         public string GraphCountryToggles { get; set; } = string.Empty;
    [YamlMember(Alias = "graphFinanceToggles")]         public string GraphFinanceToggles { get; set; } = string.Empty;
    [YamlMember(Alias = "rng")]                         public string Rng { get; set; } = string.Empty;
    [YamlMember(Alias = "funds")]                       public List<int> Funds { get; set; } = [];
    [YamlMember(Alias = "maintenance")]                 public List<int> Maintenance { get; set; } = [];
    [YamlMember(Alias = "userNotes")]                   public List<string> UserNotes { get; set; } = [];
    [YamlMember(Alias = "geoscapeDebugLog")]            public List<string> GeoscapeDebugLog { get; set; } = [];
    [YamlMember(Alias = "researchScores")]              public List<int> ResearchScores { get; set; } = [];
    [YamlMember(Alias = "incomes")]                     public List<int> Incomes { get; set; } = [];
    [YamlMember(Alias = "expenditures")]                public List<int> Expenditures { get; set; } = [];
    [YamlMember(Alias = "warned")]                      public bool Warned { get; set; }
    [YamlMember(Alias = "togglePersonalLight")]         public bool TogglePersonalLight { get; set; }
    [YamlMember(Alias = "toggleNightVision")]           public bool ToggleNightVision { get; set; }
    [YamlMember(Alias = "toggleBrightness")]            public int ToggleBrightness { get; set; }
    [YamlMember(Alias = "globeLon")]                    public double GlobeLon { get; set; }
    [YamlMember(Alias = "globeLat")]                    public double GlobeLat { get; set; }
    [YamlMember(Alias = "globeZoom")]                   public int GlobeZoom { get; set; }
    [YamlMember(Alias = "ids")]                         public Dictionary<string, int> Ids { get; set; } = [];
    [YamlMember(Alias = "countries")]                   public List<Country> Countries { get; set; } = [];
    [YamlMember(Alias = "regions")]                     public List<Region> Regions { get; set; } = [];
    [YamlMember(Alias = "bases")]                       public List<Base> Bases { get; set; } = [];
    [YamlMember(Alias = "alienMissions")]               public List<AlienMission> AlienMissions { get; set; } = [];
    [YamlMember(Alias = "geoscapeEvents")]              public List<GeoscapeEvent> GeoscapeEvents { get; set; } = [];
    [YamlMember(Alias = "generatedEvents")]             public Dictionary<string, int> GeneratedEvents { get; set; } = [];
    [YamlMember(Alias = "ufopediaRuleStatus")]          public Dictionary<string, int> UfopediaRuleStatus { get; set; } = [];
    [YamlMember(Alias = "manufactureRuleStatus")]       public Dictionary<string, int> ManufactureRuleStatus { get; set; } = [];
    [YamlMember(Alias = "researchRuleStatus")]          public Dictionary<string, int> ResearchRuleStatus { get; set; } = [];
    [YamlMember(Alias = "monthlyPurchaseLimitLog")]     public Dictionary<string, int> MonthlyPurchaseLimitLog { get; set; } = [];
    [YamlMember(Alias = "hiddenPurchaseItems")]         public Dictionary<string, int> HiddenPurchaseItems { get; set; } = [];
    [YamlMember(Alias = "customRuleCraftDeployments")]  public Dictionary<string, int> CustomRuleCraftDeployments { get; set; } = [];
    [YamlMember(Alias = "alienStrategy")]               public AlienStrategy AlienStrategy { get; set; } = new();
}
