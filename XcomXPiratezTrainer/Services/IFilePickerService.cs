namespace XcomXPiratezTrainer.Services;

public interface IFilePickerService
{
    string? GetDefaultSavePath();
    string? BrowseForSaveFile(string? initialDirectory);
    IReadOnlyList<string> GetAvailableSaveFiles(string directory);
}
