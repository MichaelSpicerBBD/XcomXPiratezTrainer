using CommunityToolkit.Mvvm.ComponentModel;
using XcomXPiratezTrainer.Models;

namespace XcomXPiratezTrainer.ViewModels;

public partial class SaveViewerViewModel : ObservableObject
{
    [ObservableProperty]
    private SaveGame? _saveGame;

    public string SaveName => SaveGame?.Header.Name ?? "No save loaded";
    public string SaveVersion => SaveGame?.Header.Version ?? string.Empty;
    public int Difficulty => SaveGame?.Data.Difficulty ?? 0;
    public string FormattedFunds => SaveGame?.Data.Funds.Count > 0 ? $"{SaveGame.Data.Funds[0]:N0}" : "0";
    public string GameDate => SaveGame?.Header.Time is { } t ? $"{t.Day}/{t.Month}/{t.Year}" : string.Empty;
    public int BaseCount => SaveGame?.Data.Bases.Count ?? 0;
    public int SoldierCount => SaveGame?.Data.Bases.Sum(b => b.Soldiers.Count) ?? 0;
    public List<Base> Bases => SaveGame?.Data.Bases ?? [];

    partial void OnSaveGameChanged(SaveGame? value)
    {
        OnPropertyChanged(nameof(SaveName));
        OnPropertyChanged(nameof(SaveVersion));
        OnPropertyChanged(nameof(Difficulty));
        OnPropertyChanged(nameof(FormattedFunds));
        OnPropertyChanged(nameof(GameDate));
        OnPropertyChanged(nameof(BaseCount));
        OnPropertyChanged(nameof(SoldierCount));
        OnPropertyChanged(nameof(Bases));
    }
}
