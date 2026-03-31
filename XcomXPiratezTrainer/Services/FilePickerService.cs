using System.IO;
using Microsoft.Win32;

namespace XcomXPiratezTrainer.Services;

public class FilePickerService : IFilePickerService
{
    private const string DefaultSavePath = @"C:\temp\Dioxine_XPiratez\user\piratez";

    public string? GetDefaultSavePath()
    {
        return Directory.Exists(DefaultSavePath) ? DefaultSavePath : null;
    }

    public string? BrowseForSaveFile(string? initialDirectory)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Save files (*.sav)|*.sav|All files (*.*)|*.*",
            InitialDirectory = initialDirectory ?? ""
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public IReadOnlyList<string> GetAvailableSaveFiles(string directory)
    {
        return Directory.GetFiles(directory, "*.sav")
            .OrderByDescending(File.GetLastWriteTime)
            .ToList();
    }
}
